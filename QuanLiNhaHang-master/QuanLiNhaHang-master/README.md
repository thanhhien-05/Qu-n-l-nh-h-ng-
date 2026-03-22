# 🍽️ Restaurant Management System

## 📌 Giới thiệu
- Đây là dự án Hệ thống quản lý nhà hàng được xây dựng bằng C# (.NET), sử dụng MySQL làm cơ sở dữ liệu.
- Hệ thống hỗ trợ các chức năng cơ bản như: Quản lý người dùng (admin / staff), quản lý bàn, món ăn, gọi món, lập hóa đơn, lưu trữ và thống kê doanh thu
- Dự án phù hợp cho bài tập lớn, tham khảo xây dựng hệ thống CRUD với C# và MySQL

## 🛠️ Công nghệ sử dụng
- C#
- MySQL
- MySql.Data
- ClosedXML

## 📂 Cấu trúc dự án
```text
QuanLiNhaHang/
├── Main.cs
├── database.cs
├──staff.cs
├──login.cs
└── ...
```
## Hướng dẫn sử dụng:
```text
Bước 1: Khởi tạo cơ sở dữ liệu
Tạo database MySQL bằng cách import file: database.sql
Bước 2: Cấu hình kết nối database QuanLiNhaHang/database.cs
string connectionString = "server=localhost;database=standaran_db;user=root;password=your_password;";
Bước 3: Cài đặt các thư viện cần thiết bằng NuGet Package Manager: MySql.Data, ClosedXML
Bước 4: Chạy chương trình
```
