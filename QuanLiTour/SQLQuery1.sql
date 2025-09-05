CREATE DATABASE QuanLyTour;
GO 
USE QuanLyTour;
GO

/**Tạo bảng tài khoản để quản lí đăng nhập**/
CREATE TABLE TaiKhoan(
	MaTK INT PRIMARY KEY IDENTITY(1,1),
	TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
	MatKhau VARCHAR(255) NOT NULL,
	VaiTro NVARCHAR(50)
);

/**Tạo bảng NhanSu để quản lí nhân sự công ty **/
CREATE TABLE NhanSu(
	MaNS INT PRIMARY KEY IDENTITY(1,1),
	HoTen NVARCHAR(100) NOT NULL,
	SoDienThoai VARCHAR(15) UNIQUE NOT NULL,
	Email VARCHAR(100) UNIQUE NOT NULL,
	ChucVu NVARCHAR(50) NOT NULL,
	MaTK INT UNIQUE NULL,
	CONSTRAINT FK_NhanSu_TaiKhoan FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK) ON DELETE SET NULL
);

/**Tạo bảng KhachHang để lưu thông tin khách hàng **/
CREATE TABLE KhachHang (
	MaSoKH INT PRIMARY KEY IDENTITY (1,1),
	HoTen NVARCHAR(100) NOT NULL,
	SoDienThoai VARCHAR(15) UNIQUE NOT NULL,
	Email VARCHAR(100) UNIQUE NOT NULL,
	DiaChi NVARCHAR(200) NULL,
	MaTK INT UNIQUE NULL,
	CONSTRAINT FK_KhachHang_TaiKhoan FOREIGN KEY(MaTK) REFERENCES TaiKhoan(MaTK) ON DELETE SET NULL
);

/** Tạo bảng Tour để lưu thông tin danh sách Tour du lịch **/
CREATE TABLE Tour(
	MaSoTour INT PRIMARY KEY IDENTITY (1,1),
	TenTour NVARCHAR(100) NOT NULL,
	LoaiTour NVARCHAR(50) NOT NULL CHECK (LoaiTour IN ('Cao cấp', 'Tiêu chuẩn', 'Tiết kiệm')),
	Gia DECIMAL (18,2) NOT NULL CHECK (Gia>=0),
	PTVanChuyen NVARCHAR(50) NOT NULL,
	ThoiGian DATETIME NULL,
	SoLuongToiDa INT NOT NULL DEFAULT 50, -- Giới hạn một tour khoảng 50 người.
	SoLuongDaDat INT NOT NULL DEFAULT 0,
	MoTa NVARCHAR (MAX) NULL
);

/**Tạo bảnh DonDatTour**/
CREATE TABLE DonDatTour(
	MaSoDonDat INT PRIMARY KEY IDENTITY (1,1),
	MaSoKH INT NOT NULL,
	NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
	TrangThai NVARCHAR(50) NOT NULL,
	MaNS INT NULL,
	TongGiaTri DECIMAL(18,2) NOT NULL DEFAULT 0, -- Tổng giá trị đơn đặt tour
	CONSTRAINT FK_DonDatTour_KhachHang FOREIGN KEY(MaSoKH)  REFERENCES KhachHang (MaSoKH),
	CONSTRAINT FK_DonDatTour_NhanSu FOREIGN KEY (MaNS) REFERENCES NhanSu (MaNS) ON DELETE SET NULL,

);

/**Tạo bảng ChiTietDonDat (Chi tiết tour trong đơn đặt) **/
CREATE TABLE ChiTietDonDat (
	MaChiTietDonDat INT PRIMARY KEY IDENTITY (1,1),
	MaSoDonDat  INT NOT NULL,
	MaSoTour INT NOT NULL,
	SoLuongVe INT NOT NULL CHECK (SoLuongVe >0),
	GiaMua DECIMAL(18,2) NOT NULL CHECK(GiaMua>=0),
	CONSTRAINT FK_ChiTietDonDat_DonDatTour FOREIGN KEY (MaSoDonDat) REFERENCES DonDatTour(MaSoDonDat),
	CONSTRAINT FK_ChiTietDonDat_Tour FOREIGN KEY (MaSoTour) REFERENCES Tour(MaSoTour)
);

/**Tạo bảng LichTrinh **/
CREATE TABLE LichTrinh (
    MaSoLichTrinh INT PRIMARY KEY IDENTITY(1,1),
    MaChiTietDonDat INT NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL CHECK (TrangThai IN ('Đang thực hiện', 'Hoàn thành', 'Hủy')),
    SoTienThanhToan DECIMAL(18,2) NULL CHECK (SoTienThanhToan >= 0),
    GhiChu NVARCHAR(MAX) NULL,
    CONSTRAINT FK_LichTrinh_ChiTietDonDat FOREIGN KEY (MaChiTietDonDat) REFERENCES ChiTietDonDat(MaChiTietDonDat)
);
