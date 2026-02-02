# 📱 Phone Care App

Phone Care App là ứng dụng WinForms (.NET 8) hỗ trợ quản lý cửa hàng sửa chữa điện thoại, bao gồm tiếp nhận máy, tạo đơn hàng, quản lý dịch vụ, kỹ thuật viên, in hóa đơn – phiếu nhận và xuất dữ liệu.

---

# Tính năng chính

##  Admin quản trị
- Quản lý nhân viên
- Quản lý chi nhánh
- Chỉ admin được phép sử dụng tính năng này

Tài khoản: admin

Mật khẩu: 123456

- Các tài khoản nhân viên khi đăng nhập tính năng quản trị sẽ disabled

Một số tài khoản đã tạo sẵn:
1. staff01 - 123456
2. staff02 - 123456

- Quản lý nhân viên
- Quản lý chi nhánh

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

## Thông tin hỗ trợ

---

# Cài đặt & chạy dự án

## 1. Clone repository
git clone https://git.pmr.vn/interns/phubt-csharp/phone-care-app.git

## 2. Mở project
Visual Studio 2022+
.NET SDK 8.0
SQL Server

## 3. Cấu hình database
- Kiểm tra chuỗi kết nối trong PhoneCareDbContext

optionsBuilder.UseSqlServer(
    "Server=.;Database=PhoneCareDB;Trusted_Connection=True;"
);

## 4. Tạo 
- Sử dụng Nuget để tạo db và seed data

Add-Migration InitDB

Update-Database

## 5. Chạy chương trình