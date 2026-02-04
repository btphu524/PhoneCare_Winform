# 📱 Phone Care App

Phone Care App là ứng dụng WinForms (.NET 8) hỗ trợ quản lý cửa hàng sửa chữa điện thoại, bao gồm tiếp nhận máy, tạo đơn hàng, quản lý dịch vụ, kỹ thuật viên, in hóa đơn – phiếu nhận và xuất dữ liệu.

---

# Tính năng chính

##  Quản trị
- Giám đốc (Admin) có quyền được quản lý toàn bộ nhân viên, chi nhánh và quản lý toàn bộ hóa đơn trong hệ thống

Tài khoản: admin

Mật khẩu: 123456

- Quản lý (Manager) có quyền được quản lý toàn bộ nhân viên, chi nhánh và quản lý hóa đơn thuộc chi nhánh của quản lý đó

Manager của chi nhánh Phố vọng

Tài khoản: staff04

Mật khẩu: 123456

- Các tài khoản nhân viên khi đăng nhập tính năng quản trị sẽ disabled, có quyền quản lý hóa đơn thuộc chi nhánh của nhân viên đó

Một số tài khoản nhân viên đã tạo sẵn:

Chi nhánh phố vọng
1. staff01 - 123456
2. staff03 - 123456

Chi nhánh Nguyễn Xiển
1. staff02 - 123456

## Quản lý đơn hàng
- Tạo / chỉnh sửa đơn hàng
- Thêm nhiều dịch vụ cho một đơn
- Lưu thông tin người tạo / người sửa
- Lưu lịch sử thay đổi (OrderHistory, OrderDetailHistory)
- In hóa đơn thanh toán
- In phiếu nhận máy
- Xuất Excel từ DataGridView (Hỗ trợ .NET 8 bằng ClosedXML)

## Quản lý tài khoản
- Xem thông tin tài khoản
- Đổi mật khẩu

## Đăng nhập / Đăng xuất tài khoản

## Thông tin hỗ trợ phần mềm

# Công nghệ sử dụng
- .NET Framework / .NET 8
- WinForms
- Entity Framework
- SQL Server
- ClosedXML (export Excel)
- XPrinter (in hóa đơn)
- Hash pasword: thuật toán PBKDF2

# Cài đặt & chạy dự án

1. Clone repository
git clone https://git.pmr.vn/interns/phubt-csharp/phone-care-app.git

2. Mở project
Visual Studio 2022+
.NET SDK 8.0
SQL Server

3. Cấu hình database
- Kiểm tra chuỗi kết nối trong dbconfig.json

optionsBuilder.UseSqlServer(
    "Server=.;Database=PhoneCareDB;Trusted_Connection=True;"
);

4. Tạo DB bằng code first
- Sử dụng Nuget để tạo db và seed data

Add-Migration InitDB

Update-Database

5. Chạy chương trình