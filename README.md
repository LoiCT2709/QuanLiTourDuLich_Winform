# 🧳 Tour Management System – C# WinForms

A desktop application developed using **C# WinForms** and **SQL Server** to manage  
tour information, customers, bookings, itineraries, and statistical reports.  
This project was implemented as a **midterm assignment** for the **.NET Technology** course  
at **Ton Duc Thang University**.

---

## 📌 Project Overview
The system provides a complete solution for managing travel tours, including different  
tour types such as **Premium**, **Standard**, and **Budget**.  
It supports role-based access control, data import/export, and reporting features  
to assist administrators in managing tour operations efficiently.

---

## ✨ Main Features

### 🔐 Authentication & Authorization
- User login
- Role-based access control (Admin / User)
- Permission-based feature access

---

### 🗺 Tour Management
- View list of available tours
- Search tours by code or name
- Filter tours by:
  - Tour type
  - Budget
  - Transportation method
- Add, update, delete tour information
- Import tour data from Excel

---

### 👥 Customer Management
- View customer list
- Search customers by:
  - Name
  - Phone number
  - Address
- Add, update, delete customer information
- Export customer data to Excel

---

### 📝 Booking Management
- View tour booking list
- Create new bookings
- Update and delete bookings
- View booking details
- Search bookings by:
  - Booking code
  - Customer
  - Booking date

---

### 📅 Itinerary Management
- View itineraries with status:
  - In progress
  - Completed
  - Cancelled
- Search itineraries by tour name or itinerary code
- Add, update, delete itineraries
- Filter itineraries by status

---

### 📊 Reports & Statistics
- Monthly revenue reports
- Revenue by tour type
- Tour quantity distribution
- Export reports to **Excel** or **PDF**

---

## 🧱 Technologies Used

### 🔹 Programming Language
- C#

### 🔹 Framework
- Windows Forms (WinForms)

### 🔹 Database
- SQL Server

---

## 🗃 Database Overview
The database is designed with multiple related entities:
- User accounts with roles and permissions
- Customers and employees
- Tours with capacity constraints
- Bookings and booking details
- Itineraries associated with booking details
- Revenue and statistical data

The system ensures data consistency, relationship integrity, and role-based access control.

---

## ▶️ How to Run the Project

### 1️⃣ Open the solution
Open the project using **Visual Studio**.

---

### 2️⃣ Configure SQL Server
Ensure SQL Server is installed and running on your machine.

---

### 3️⃣ Update connection string
Update the SQL Server connection string in the configuration file with your server name.

---

### 4️⃣ Run the application
Press **F5** in Visual Studio to start the WinForms application.

---

## 🎓 Academic Information
- **Course:** .NET Technology
- **Institution:** Ton Duc Thang University
- **Instructor:** GV. Đặng Ngọc Vũ
- **Project Type:** Midterm Report

---

## 👨‍💻 Authors
- **Trần Khiết Lôi**
- Nguyễn Vũ Thanh Liêm  
- Huỳnh Kiến Đông Duy  


---

## 📌 Notes
This project focuses on practicing:
- Desktop application development with WinForms
- SQL Server database design
- Role-based access control
- CRUD operations
- Data import/export and reporting
