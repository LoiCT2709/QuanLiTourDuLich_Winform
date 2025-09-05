USE MASTER
--DROP DATABASE QuanLiTourDL
CREATE DATABASE QuanLiTourDL;
GO

USE QuanLiTourDL;
GO
						
CREATE TABLE TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(50) NOT NULL 
);
GO

CREATE TABLE Quyen (
    MaQuyen INT IDENTITY(1,1) PRIMARY KEY,
    TenQuyen NVARCHAR(50) NOT NULL UNIQUE -- Ví dụ: XemTour, QuanLyTour, DatTour
);
GO

CREATE TABLE TaiKhoan_Quyen (
    MaTK INT NOT NULL,
    MaQuyen INT NOT NULL,
    PRIMARY KEY (MaTK, MaQuyen),
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK) ON DELETE CASCADE,
    FOREIGN KEY (MaQuyen) REFERENCES Quyen(MaQuyen) ON DELETE CASCADE
);
GO

CREATE TABLE NhanSu(
	MaNS INT PRIMARY KEY IDENTITY(1,1),
	HoTen NVARCHAR(100) NOT NULL,
	SoDienThoai VARCHAR(15) UNIQUE NOT NULL,
	Email VARCHAR(100) UNIQUE NOT NULL,
	ChucVu NVARCHAR(50) NOT NULL,
	MaTK INT UNIQUE NULL,
	CONSTRAINT FK_NhanSu_TaiKhoan FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK) ON DELETE SET NULL
);
GO

CREATE TABLE KhachHang (
	MaSoKH INT PRIMARY KEY IDENTITY (1,1),
	HoTen NVARCHAR(100) NOT NULL,
	SoDienThoai VARCHAR(15) UNIQUE NOT NULL,
	Email VARCHAR(100) UNIQUE NOT NULL,
	DiaChi NVARCHAR(200) NULL,
	MaTK INT UNIQUE NULL,
	CONSTRAINT FK_KhachHang_TaiKhoan FOREIGN KEY(MaTK) REFERENCES TaiKhoan(MaTK) ON DELETE SET NULL
);
GO

CREATE TABLE Tour(
	MaSoTour INT PRIMARY KEY IDENTITY (1,1),
	TenTour NVARCHAR(100) NOT NULL,
	LoaiTour NVARCHAR(50) NOT NULL CHECK (LoaiTour IN (N'Cao cấp', N'Tiêu chuẩn', N'Tiết kiệm')),
	Gia DECIMAL (18,2) NOT NULL CHECK (Gia>=0),
	PTVanChuyen NVARCHAR(50) NOT NULL,
	ThoiGian DATETIME NULL,
	SoLuongToiDa INT NOT NULL DEFAULT 50, -- Giới hạn một tour khoảng 50 người.
	SoLuongDaDat INT NOT NULL DEFAULT 0,
	MoTa NVARCHAR (MAX) NULL
);
GO

CREATE TABLE DonDatTour(
	MaSoDonDat INT PRIMARY KEY IDENTITY (1,1),
	MaSoKH INT NOT NULL,
	NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
	TrangThai NVARCHAR(50) NOT NULL CHECK (TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận', N'Hủy')),
	MaNS INT NULL,
	TongGiaTri DECIMAL(18,2) NOT NULL DEFAULT 0, -- Tổng giá trị đơn đặt tour
	CONSTRAINT FK_DonDatTour_KhachHang FOREIGN KEY(MaSoKH)  REFERENCES KhachHang (MaSoKH),
	CONSTRAINT FK_DonDatTour_NhanSu FOREIGN KEY (MaNS) REFERENCES NhanSu (MaNS) ON DELETE SET NULL,

);
GO

CREATE TABLE ChiTietDonDat (
	MaChiTietDonDat INT PRIMARY KEY IDENTITY (1,1),
	MaSoDonDat  INT NOT NULL,
	MaSoTour INT NOT NULL,
	SoLuongVe INT NOT NULL CHECK (SoLuongVe >0),
	GiaMua DECIMAL(18,2) NOT NULL CHECK(GiaMua>=0),
	CONSTRAINT FK_ChiTietDonDat_DonDatTour FOREIGN KEY (MaSoDonDat) REFERENCES DonDatTour(MaSoDonDat),
	CONSTRAINT FK_ChiTietDonDat_Tour FOREIGN KEY (MaSoTour) REFERENCES Tour(MaSoTour)
);
GO

CREATE TABLE LichTrinh (
    MaSoLichTrinh INT PRIMARY KEY IDENTITY(1,1),
    MaChiTietDonDat INT NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL CHECK (TrangThai IN (N'Đang thực hiện', N'Hoàn thành', N'Hủy')),
    SoTienThanhToan DECIMAL(18,2) NULL CHECK (SoTienThanhToan >= 0),
    GhiChu NVARCHAR(MAX) NULL,
    CONSTRAINT FK_LichTrinh_ChiTietDonDat FOREIGN KEY (MaChiTietDonDat) REFERENCES ChiTietDonDat(MaChiTietDonDat)
);
GO

--Tạo Procedure proc_login:
CREATE PROCEDURE proc_login
    @tendangnhap NVARCHAR(50),
    @matkhau NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    -- Kiểm tra tài khoản trong bảng TaiKhoan
    SELECT TenDangNhap 
    FROM TaiKhoan
    WHERE TenDangNhap = @tendangnhap AND MatKhau = @matkhau;
END;
GO

--Thêm một vài dữ liệu mẫu:
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
VALUES 
	('admin', 'admin123', 'Admin'), 
    (N'Trần Khiết Lôi', 'Loidepzai', 'User'),
	(N'khach02', 'guess123', 'User'),
	(N'khach03', 'guess123', 'User'),
	(N'khach04', 'guess123', 'User'),
	(N'khach05', 'guess123', 'User');
GO
SELECT * FROM TaiKhoan


INSERT INTO Quyen (TenQuyen)
VALUES 
    ('XemTour'), 
    ('QuanLyTour'), 
    ('DatTour'), 
    ('QuanLyNguoiDung'), 
    ('HuongDanVien'), 
    ('XemBaoCaoThongKe');
GO
SELECT * FROM QUYEN

-- Admin có tất cả quyền
INSERT INTO TaiKhoan_Quyen (MaTK, MaQuyen)
SELECT 1, MaQuyen FROM Quyen;
GO

EXEC proc_login 'admin', 'admin123';
GO


-- User chỉ có quyền xem tour và đặt tour
INSERT INTO TaiKhoan_Quyen (MaTK, MaQuyen) 
VALUES 
    (2, 1), -- XemTour
    (2, 3), -- DatTour
	(3, 1),
	(3, 3),
	(4, 1),
	(4, 3),
	(5, 1),
	(5, 3),
	(6, 1),
	(6, 3);
GO
SELECT * FROM TaiKhoan_Quyen


--Thêm dữ liệu cho bảng NhanSu
INSERT INTO NhanSu (HoTen, SoDienThoai, Email, ChucVu, MaTK) VALUES 
(N'Quản Trị Viên', '0909999xxx', 'admin@example.com', N'Quản Trị Viên', 1),
(N'Trần Khiết Lôi', '0909998xxx', 'LoiDZ@example.com', N'Quản Lý', 2)
GO

--Thêm dữ liệu mẫu cho bảng KhachHang
INSERT INTO KhachHang (HoTen, SoDienThoai, Email, DiaChi, MaTK) VALUES
(N'Nguyễn Văn An', '0987654321', 'an.nguyen@example.com', N'123 Lê Lợi, Q.1, TP.HCM', 3),
(N'Lê Đặng Trúc Quỳnh', '0978123456', 'bich.tran@example.com', N'456 Nguyễn Huệ, Q.3, TP.HCM', 4),
(N'Phạm Quang Huy', '0912345678', 'huy.pham@example.com', N'789 Hai Bà Trưng, Q.5, TP.HCM', 5),
(N'Hoàng Thị Lan', '0923456789', 'lan.hoang@example.com', N'27 Võ Thị Sáu, Q. Bình Thạnh, TP.HCM', 6);
GO

--Thêm dữ liệu mẫu cho bảng Tour
INSERT INTO Tour (TenTour, LoaiTour, Gia, PTVanChuyen, ThoiGian, SoLuongToiDa, SoLuongDaDat, MoTa) VALUES
(N'Khám phá Hà Nội 3 ngày 2 đêm', N'Tiêu chuẩn', 4500000.00, N'Máy bay', '2025-04-15', 30, 15, N'Chuyến đi khám phá những địa điểm nổi tiếng của thủ đô Hà Nội.'),
(N'Du lịch Đà Nẵng - Hội An 4 ngày 3 đêm', N'Cao cấp', 8200000.00, N'Máy bay', '2025-05-20', 20, 18, N'Trải nghiệm nghỉ dưỡng cao cấp tại Đà Nẵng và khám phá phố cổ Hội An.'),
(N'Phượt Tây Bắc mùa lúa chín 5 ngày 4 đêm', N'Tiết kiệm', 2800000.00, N'Xe máy', '2025-09-10', 15, 10, N'Hành trình khám phá vẻ đẹp hùng vĩ của Tây Bắc vào mùa lúa chín.'),
(N'Vui chơi tại Phú Quốc 3 ngày 2 đêm', N'Tiêu chuẩn', 5500000.00, N'Tàu cao tốc', '2025-07-01', 40, 25, N'Tận hưởng những bãi biển tuyệt đẹp và các khu vui chơi giải trí tại đảo ngọc Phú Quốc.'),
(N'Khám phá miền Tây sông nước 2 ngày 1 đêm', N'Tiết kiệm', 1800000.00, N'Thuyền', '2025-06-05', 25, 22, N'Trải nghiệm cuộc sống sông nước đặc trưng của miền Tây Nam Bộ.'),
(N'Nghỉ dưỡng tại Nha Trang 5 ngày 4 đêm', N'Cao cấp', 9500000.00, N'Ô tô', '2025-08-12', 18, 12, N'Kỳ nghỉ thư giãn tại các resort sang trọng ở Nha Trang.'),
(N'City tour TP. Hồ Chí Minh 1 ngày', N'Tiêu chuẩn', 800000.00, N'Ô tô', '2025-04-05', 50, 35, N'Tham quan các địa điểm lịch sử và văn hóa nổi tiếng của TP. Hồ Chí Minh.'),
(N'Leo núi Fansipan 2 ngày 1 đêm', N'Tiêu chuẩn', 3500000.00, N'Cáp treo', '2025-10-25', 10, 8, N'Chinh phục đỉnh Fansipan - nóc nhà Đông Dương.'),
(N'Du thuyền Hạ Long 2 ngày 1 đêm', N'Cao cấp', 7000000.00, N'Du thuyền', '2025-11-15', 16, 14, N'Ngắm cảnh quan tuyệt đẹp của Vịnh Hạ Long trên du thuyền sang trọng.'),
(N'Khám phá Huế mộng mơ 3 ngày 2 đêm', N'Tiêu chuẩn', 4000000.00, N'Tàu hỏa', '2025-07-15', 35, 28, N'Tham quan các lăng tẩm, chùa chiền cổ kính tại cố đô Huế.');
GO

--Thêm dữ liệu mẫu cho bảng Đơn đặt tour
--INSERT INTO DonDatTour (MaSoKH, NgayDat, TrangThai, MaNS, TongGiaTri) VALUES

--Thêm dữ liệu mẫu cho bảng Chi tiết Đơn đặt tour
--INSERT INTO ChiTietDonDat (MaSoDonDat, MaSoTour, SoLuongVe, GiaMua) VALUES

--Thêm dữ liệu cho bảng lịch trình 
--INSERT INTO LichTrinh (MaChiTietDonDat, TrangThai, SoTienThanhToan, GhiChu)

--Procedure tạo tên đăng nhập cho KH
CREATE FUNCTION dbo.RemoveDiacritics (@input NVARCHAR(100))
RETURNS NVARCHAR(100)
AS
BEGIN
    DECLARE @output NVARCHAR(100) = @input;

    SET @output = REPLACE(@output, N'à', N'a');
    SET @output = REPLACE(@output, N'á', N'a');
    SET @output = REPLACE(@output, N'ả', N'a');
    SET @output = REPLACE(@output, N'ã', N'a');
    SET @output = REPLACE(@output, N'ạ', N'a');
    SET @output = REPLACE(@output, N'â', N'a');
    SET @output = REPLACE(@output, N'ầ', N'a');
    SET @output = REPLACE(@output, N'ấ', N'a');
    SET @output = REPLACE(@output, N'ẩ', N'a');
    SET @output = REPLACE(@output, N'ẫ', N'a');
    SET @output = REPLACE(@output, N'ậ', N'a');
    SET @output = REPLACE(@output, N'ê', N'e');
    SET @output = REPLACE(@output, N'ề', N'e');
    SET @output = REPLACE(@output, N'ế', N'e');
    SET @output = REPLACE(@output, N'ể', N'e');
    SET @output = REPLACE(@output, N'ễ', N'e');
    SET @output = REPLACE(@output, N'ệ', N'e');
    SET @output = REPLACE(@output, N'ì', N'i');
    SET @output = REPLACE(@output, N'í', N'i');
    SET @output = REPLACE(@output, N'ỉ', N'i');
    SET @output = REPLACE(@output, N'ĩ', N'i');
    SET @output = REPLACE(@output, N'ị', N'i');
    SET @output = REPLACE(@output, N'ò', N'o');
    SET @output = REPLACE(@output, N'ó', N'o');
    SET @output = REPLACE(@output, N'ỏ', N'o');
    SET @output = REPLACE(@output, N'õ', N'o');
    SET @output = REPLACE(@output, N'ọ', N'o');
    SET @output = REPLACE(@output, N'ô', N'o');
    SET @output = REPLACE(@output, N'ồ', N'o');
    SET @output = REPLACE(@output, N'ố', N'o');
    SET @output = REPLACE(@output, N'ổ', N'o');
    SET @output = REPLACE(@output, N'ỗ', N'o');
    SET @output = REPLACE(@output, N'ộ', N'o');
    SET @output = REPLACE(@output, N'ù', N'u');
    SET @output = REPLACE(@output, N'ú', N'u');
    SET @output = REPLACE(@output, N'ủ', N'u');
    SET @output = REPLACE(@output, N'ũ', N'u');
    SET @output = REPLACE(@output, N'ụ', N'u');
    SET @output = REPLACE(@output, N'ư', N'u');
    SET @output = REPLACE(@output, N'ừ', N'u');
    SET @output = REPLACE(@output, N'ứ', N'u');
    SET @output = REPLACE(@output, N'ử', N'u');
    SET @output = REPLACE(@output, N'ữ', N'u');
    SET @output = REPLACE(@output, N'ự', N'u');
    SET @output = REPLACE(@output, N'ỳ', N'y');
    SET @output = REPLACE(@output, N'ý', N'y');
    SET @output = REPLACE(@output, N'ỷ', N'y');
    SET @output = REPLACE(@output, N'ỹ', N'y');
    SET @output = REPLACE(@output, N'ỵ', N'y');
	SET @output = REPLACE(@output, N'đ', N'd');

    RETURN @output;
END
GO


CREATE PROCEDURE CreateTaiKhoan
    @HoTen NVARCHAR(100)
AS
BEGIN
    DECLARE @TenDangNhap NVARCHAR(100);
    DECLARE @MatKhau NVARCHAR(100);
    DECLARE @VaiTro NVARCHAR(50) = 'User';
    DECLARE @MaTK INT;
    DECLARE @MaxMaTK INT;

    -- Lấy mã tài khoản lớn nhất và cộng thêm 1
    SELECT @MaxMaTK = ISNULL(MAX(MaTK), 0) FROM TaiKhoan;
    SET @MaTK = @MaxMaTK + 1;

    -- Sử dụng hàm loại bỏ dấu
    SET @TenDangNhap = dbo.RemoveDiacritics(@HoTen);
    SET @TenDangNhap = REPLACE(@TenDangNhap, ' ', ''); -- Bỏ khoảng trắng
    SET @TenDangNhap = LOWER(@TenDangNhap); -- Chuyển thành chữ thường

    -- Thêm mã tài khoản vào tên đăng nhập
    SET @TenDangNhap = @TenDangNhap + CAST(@MaTK AS NVARCHAR(10));

	 -- Tạo mật khẩu
    SET @MatKhau = @TenDangNhap;

    -- Thực hiện insert vào bảng TaiKhoan
    INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
    VALUES (@TenDangNhap, @MatKhau, @VaiTro);

    -- Trả về ID tài khoản
    SELECT @MaTK AS MaTK;
END
GO


CREATE PROCEDURE CheckSDTKhachHangExists
    @SoDienThoai NVARCHAR(15)
AS
BEGIN
    DECLARE @Exists INT;

    SELECT @Exists = COUNT(*)
    FROM KhachHang
    WHERE SoDienThoai = @SoDienThoai;

    IF @Exists > 0
    BEGIN
        SELECT 1 AS IsExists; -- Tồn tại
    END
    ELSE
    BEGIN
        SELECT 0 AS IsExists; -- Không tồn tại
    END
END
GO


CREATE PROCEDURE CheckEmailKhachHangExists
    @Email NVARCHAR(100)
AS
BEGIN
    DECLARE @Exists INT;

    SELECT @Exists = COUNT(*)
    FROM KhachHang
    WHERE Email = @Email;

    IF @Exists > 0
    BEGIN
        SELECT 1 AS IsExists; -- Tồn tại
    END
    ELSE
    BEGIN
        SELECT 0 AS IsExists; -- Không tồn tại
    END
END
GO


CREATE PROCEDURE UpdateCheckSDTKhachHangExists
	@MaSoKH INT,
    @SoDienThoai NVARCHAR(15)
AS
BEGIN
    DECLARE @Exists INT;

    SELECT @Exists = COUNT(*)
    FROM KhachHang
    WHERE SoDienThoai = @SoDienThoai AND MaSoKH <> @MaSoKH;

    IF @Exists > 0
    BEGIN
        SELECT 1 AS IsExists; -- Tồn tại
    END
    ELSE
    BEGIN
        SELECT 0 AS IsExists; -- Không tồn tại
    END
END
GO


CREATE PROCEDURE UpdateCheckEmailKhachHangExists
	@MaSoKH INT,
    @Email NVARCHAR(100)
AS
BEGIN
    DECLARE @Exists INT;

    SELECT @Exists = COUNT(*)
    FROM KhachHang
    WHERE Email = @Email AND MaSoKH <> @MaSoKH;

    IF @Exists > 0
    BEGIN
        SELECT 1 AS IsExists; -- Tồn tại
    END
    ELSE
    BEGIN
        SELECT 0 AS IsExists; -- Không tồn tại
    END
END
GO


--Stored Procedure lấy mã đơn đặt tour
CREATE PROCEDURE GetNextMaSoDonDat
AS
BEGIN
    DECLARE @NextID INT
    SELECT @NextID = ISNULL(MAX(MaSoDonDat), 0) + 1 FROM DonDatTour
    SELECT @NextID AS NextMaSoDonDat
END
GO


--Stored Procedure tính tổng giá trị đơn đặt
CREATE PROCEDURE TinhTongGiaTriDonDat
    @MaSoDonDat INT
AS
BEGIN
    DECLARE @TongGia DECIMAL(18,2)
    SELECT @TongGia = SUM(SoLuongVe * GiaMua)
    FROM ChiTietDonDat
    WHERE MaSoDonDat = @MaSoDonDat

    UPDATE DonDatTour
    SET TongGiaTri = @TongGia
    WHERE MaSoDonDat = @MaSoDonDat
END


