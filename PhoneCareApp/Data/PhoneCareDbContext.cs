using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using PhoneCareAPI.Models.DB;
using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Data
{
    public class PhoneCareDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(AppConfig.GetConnectionString());
                //optionsBuilder.UseSqlServer("Server=.;Database=PhoneCareDB;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }


        // DBSet
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Workplace> Workplaces => Set<Workplace>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
        public DbSet<Status> Statuses => Set<Status>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ServiceLevel> ServiceLevels => Set<ServiceLevel>();
        public DbSet<OrderHistory> OrderHistories => Set<OrderHistory>();
        public DbSet<OrderDetailHistory> OrderDetailHistories => Set<OrderDetailHistory>();
        public DbSet<Developer> Developers => Set<Developer>();


        // Config DB structure
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
             
            
            // Employee
            modelBuilder.Entity<Employee>(e =>
            {
                e.HasKey(x => x.EmployeeId);

                e.Property(x => x.FullName)
                    .IsRequired()
                    .HasMaxLength(150);

                e.Property(x => x.Username)
                    .IsRequired()
                    .HasMaxLength(50);

                e.HasIndex(x => x.Username).IsUnique();

                e.Property(x => x.Password)
                    .IsRequired()
                    .HasMaxLength(255);

                e.Property(x => x.Email)
                    .HasMaxLength(100);

                e.Property(x => x.Phone)
                    .HasMaxLength(20);

                e.Property(x => x.Role)
                    .IsRequired()
                    .HasMaxLength(50);

                e.Property(x => x.IsDeleted)
                    .HasDefaultValue(false);

                e.HasOne(x => x.Workplace)
                    .WithMany(w => w.Employees)
                    .HasForeignKey(x => x.WorkplaceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // Workplace
            modelBuilder.Entity<Workplace>(w =>
            {
                w.HasKey(x => x.WorkplaceId);

                w.Property(x => x.Code)
                    .IsRequired()
                    .HasMaxLength(20);

                w.HasIndex(x => x.Code).IsUnique();

                w.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                w.Property(x => x.Address)
                    .HasMaxLength(255);

                w.Property(x => x.HomePhone)
                    .HasMaxLength(20);

                w.Property(x => x.Hotline)
                    .HasMaxLength(20);

                w.Property(x => x.IsDeleted)
                    .HasDefaultValue(false);
            });


            // Order
            modelBuilder.Entity<Order>(o =>
            {
                o.HasKey(x => x.OrderId);

                o.Property(x => x.CusName)
                    .IsRequired()
                    .HasMaxLength(150);

                o.Property(x => x.CusPhone)
                    .IsRequired()
                    .HasMaxLength(20);

                o.Property(x => x.CusAddress)
                    .IsRequired()
                    .HasMaxLength(250);

                o.Property(x => x.ProductModel)
                    .IsRequired()
                    .HasMaxLength(150);

                o.Property(x => x.ProductIMEI)
                    .IsRequired()
                    .HasMaxLength(50);

                o.Property(x => x.ProductColor)
                    .IsRequired()
                    .HasMaxLength(50);

                o.Property(x => x.ProductPassword)
                    .IsRequired()
                    .HasMaxLength(50);

                o.Property(x => x.OrderNote)
                    .IsRequired()
                    .HasMaxLength(500);

                o.Property(x => x.ServiceName)
                    .IsRequired()
                    .HasMaxLength(250);

                o.Property(x => x.ServiceLevel)
                    .IsRequired()
                    .HasMaxLength(50);

                o.Property(x => x.Technician)
                    .IsRequired()
                    .HasMaxLength(150);

                o.Property(x => x.TotalAmount)
                    .HasPrecision(18, 2);

                o.Property(x => x.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(100);

                o.Property(x => x.ModifyBy)
                    .IsRequired()
                    .HasMaxLength(100);

                o.Property(x => x.DateCreated)
                    .HasDefaultValueSql("GETDATE()");

                o.HasIndex(x => x.CusPhone);

                o.HasOne(x => x.Employee)
                    .WithMany(e => e.Orders)
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                o.HasOne(x => x.Workplace)
                    .WithMany(w => w.Orders)
                    .HasForeignKey(x => x.WorkplaceId)
                    .OnDelete(DeleteBehavior.Restrict);

                o.HasOne(x => x.Status)
                    .WithMany()
                    .HasForeignKey(x => x.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // OrderDetail
            modelBuilder.Entity<OrderDetail>(d =>
            {
                d.HasKey(x => x.OrderDetailId);

                d.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                d.Property(x => x.Price)
                    .HasPrecision(18, 2);

                d.Property(x => x.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(100);

                d.Property(x => x.ModifyBy)
                    .IsRequired()
                    .HasMaxLength(100);

                d.Property(x => x.DateCreated)
                    .HasDefaultValueSql("GETDATE()");

                d.Property(x => x.DateModify)
                    .IsRequired(false);

                d.HasOne(x => x.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            // Service
            modelBuilder.Entity<Service>(s =>
            {
                s.HasKey(x => x.ServiceId);

                s.Property(x => x.ServiceName)
                    .IsRequired()
                    .HasMaxLength(150);

                s.HasIndex(x => x.ServiceName).IsUnique();
            });


            // ServiceLevel
            modelBuilder.Entity<ServiceLevel>(sl =>
            {
                sl.HasKey(x => x.ServiceLevelId);

                sl.Property(x => x.LevelName)
                    .IsRequired()
                    .HasMaxLength(50);

                sl.Property(x => x.ExtraPrice)
                    .HasPrecision(18, 2);
            });


            // OrderHistory
            modelBuilder.Entity<OrderHistory>(h =>
            {
                h.HasKey(x => x.OrderHistoryId);

                h.Property(x => x.TotalAmount)
                    .HasPrecision(18, 2);

                h.Property(x => x.DateCreated)
                    .HasDefaultValueSql("GETDATE()");

                h.HasIndex(x => x.OrderId);
            });


            // OrderDetailHistory
            modelBuilder.Entity<OrderDetailHistory>(d =>
            {
                d.HasKey(x => x.OrderDetailHistoryId);

                d.Property(x => x.Price)
                    .HasPrecision(18, 2);

                d.Property(x => x.DateCreated)
                    .HasDefaultValueSql("GETDATE()");

                d.HasIndex(x => x.OrderDetailId);
            });


            // Deverlopers
            modelBuilder.Entity<Developer>(d =>
            {
                d.HasKey(x => x.DevId);

                d.Property(x => x.DevName)
                    .IsRequired()
                    .HasMaxLength(150);

                d.Property(x => x.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                d.Property(x => x.Phone)
                    .IsRequired()
                    .HasMaxLength(20);
            });






            // Seed Workplace
            modelBuilder.Entity<Workplace>().HasData(
                new Workplace
                {
                    WorkplaceId = 1,
                    Code = "PV",
                    Name = "Chi nhánh Phố Vọng",
                    Address = "314 Phố Vọng",
                    HomePhone = "0281111111",
                    Hotline = "0909000001",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                },
                new Workplace
                {
                    WorkplaceId = 2,
                    Code = "NX",
                    Name = "Chi nhánh Nguyễn Xiển",
                    Address = "154 Nguyễn Xiển",
                    HomePhone = "0282222222",
                    Hotline = "0909000002",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                },
                new Workplace
                {
                    WorkplaceId = 3,
                    Code = "HN",
                    Name = "Chi nhánh Hào Nam",
                    Address = "33 Hào Nam",
                    HomePhone = "0283333333",
                    Hotline = "0909000003",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                }
            );

            // Seed Employee
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                    FullName = "Admin System",
                    Username = "admin",
                    Password = "123456",
                    Email = "admin@phonecare.com",
                    Phone = "0909123456",
                    Role = "Admin",
                    WorkplaceId = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                },
                new Employee
                {
                    EmployeeId = 2,
                    FullName = "Nguyễn Văn A",
                    Username = "staff01",
                    Password = "123456",
                    Email = "staff01@phonecare.com",
                    Phone = "0909234567",
                    Role = "Technician",
                    WorkplaceId = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                },
                new Employee
                {
                    EmployeeId = 3,
                    FullName = "Phạm Trung B",
                    Username = "staff02",
                    Password = "123456",
                    Email = "staff02@phonecare.com",
                    Phone = "0909345678",
                    Role = "Technician",
                    WorkplaceId = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                },
                new Employee
                {
                    EmployeeId = 4,
                    FullName = "Trần Thị C",
                    Username = "staff03",
                    Password = "123456",
                    Email = "staff03@phonecare.com",
                    Phone = "0909456789",
                    Role = "Cashier",
                    WorkplaceId = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                }
            );

            // Seed Status
            modelBuilder.Entity<Status>().HasData(
                new Status { StatusId = 1, StatusName = "Tiếp nhận", Description = "Máy vừa được tiếp nhận" },
                new Status { StatusId = 2, StatusName = "Đang sửa", Description = "Kỹ thuật viên đang sửa chữa" },
                new Status { StatusId = 3, StatusName = "Chờ linh kiện", Description = "Đang chờ linh kiện thay thế" },
                new Status { StatusId = 4, StatusName = "Hoàn thành", Description = "Sửa xong, chờ trả khách" },
                new Status { StatusId = 5, StatusName = "Không sửa được", Description = "Máy lỗi nặng, không thể sửa" },
                new Status { StatusId = 6, StatusName = "Khách hủy đơn", Description = "Khách hủy dịch vụ sửa chữa" },
                new Status { StatusId = 7, StatusName = "Đã trả máy", Description = "Khách đã nhận máy" }
            );

            // Seed Service
            modelBuilder.Entity<Service>().HasData(
                new Service { ServiceId = 1, ServiceName = "Bảo hành", Description = "Bảo hành các lỗi liên quan đến phần mềm, lỗi nhà phát hành" },
                new Service { ServiceId = 2, ServiceName = "Sửa chữa", Description = "Sửa chữa lỗi xảy ra do người dùng" },
                new Service { ServiceId = 3, ServiceName = "Cài đặt", Description = "Cài đặt phần mềm" },
                new Service { ServiceId = 4, ServiceName = "Vệ sinh", Description = "Vệ sinh, làm sạch máy" }
            );

            // Seed ServiceLevel
            modelBuilder.Entity<ServiceLevel>().HasData(
                new ServiceLevel
                {
                    ServiceLevelId = 1,
                    LevelName = "Tiêu chuẩn",
                    Description = "Thời gian sửa bình thường",
                    ExtraPrice = 0
                },
                new ServiceLevel
                {
                    ServiceLevelId = 2,
                    LevelName = "Nhanh",
                    Description = "Ưu tiên sửa nhanh",
                    ExtraPrice = 50000
                },
                new ServiceLevel
                {
                    ServiceLevelId = 3,
                    LevelName = "Hỏa tốc",
                    Description = "Sửa ngay lập tức",
                    ExtraPrice = 100000
                }
            );

            // Seed Order
            modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, CusName = "Nguyễn Minh Quân", CusPhone = "0909000001", CusAddress = "12 Kim Mã, Ba Đình, Hà Nội", ProductModel = "iPhone 12 Pro", ProductIMEI = "IMEI0000000001", ProductColor = "Đen", ProductPassword = "1234", OrderNote = "Máy sập nguồn đột ngột, không thể khởi động lại", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20), EmployeeId = 1, WorkplaceId = 1, StatusId = 1 },
            new Order { OrderId = 2, CusName = "Trần Thị Lan", CusPhone = "0909000002", CusAddress = "45 Dịch Vọng, Cầu Giấy, Hà Nội", ProductModel = "iPhone 13", ProductIMEI = "IMEI0000000002", ProductColor = "Trắng", ProductPassword = "5678", OrderNote = "Pin tụt rất nhanh dù không sử dụng nhiều", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 21), EmployeeId = 2, WorkplaceId = 1, StatusId = 2 },
            new Order { OrderId = 3, CusName = "Lê Hoàng Nam", CusPhone = "0909000003", CusAddress = "89 Xuân Thủy, Cầu Giấy, Hà Nội", ProductModel = "Samsung Galaxy S22", ProductIMEI = "IMEI0000000003", ProductColor = "Đen", ProductPassword = "1111", OrderNote = "Màn hình xuất hiện sọc xanh và chớp tắt liên tục", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 1200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22), EmployeeId = 3, WorkplaceId = 1, StatusId = 3 },
            new Order { OrderId = 4, CusName = "Phạm Thu Hằng", CusPhone = "0909000004", CusAddress = "102 Nguyễn Trãi, Thanh Xuân, Hà Nội", ProductModel = "iPhone 11", ProductIMEI = "IMEI0000000004", ProductColor = "Đỏ", ProductPassword = "2222", OrderNote = "Loa ngoài bị rè, âm thanh nhỏ và méo tiếng", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 23), EmployeeId = 1, WorkplaceId = 2, StatusId = 4 },
            new Order { OrderId = 5, CusName = "Vũ Đức Long", CusPhone = "0909000005", CusAddress = "18 Trần Thái Tông, Cầu Giấy, Hà Nội", ProductModel = "Xiaomi 12", ProductIMEI = "IMEI0000000005", ProductColor = "Xanh", ProductPassword = "3333", OrderNote = "Máy treo logo khi khởi động, không vào được hệ điều hành", ServiceName = "Cài đặt", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 350000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24), EmployeeId = 2, WorkplaceId = 2, StatusId = 5 },
            new Order { OrderId = 6, CusName = "Đỗ Thị Mai", CusPhone = "0909000006", CusAddress = "55 Lạc Long Quân, Tây Hồ, Hà Nội", ProductModel = "Oppo A96", ProductIMEI = "IMEI0000000006", ProductColor = "Đen", ProductPassword = "4444", OrderNote = "Cắm sạc không vào pin, cổng sạc bị lỏng", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 25), EmployeeId = 3, WorkplaceId = 1, StatusId = 6 },
            new Order { OrderId = 7, CusName = "Hoàng Văn Tùng", CusPhone = "0909000007", CusAddress = "9 Hoàng Quốc Việt, Cầu Giấy, Hà Nội", ProductModel = "Vivo Y20", ProductIMEI = "IMEI0000000007", ProductColor = "Trắng", ProductPassword = "5555", OrderNote = "Máy chạy chậm, giật lag nhiều khi sử dụng", ServiceName = "Vệ sinh", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 250000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26), EmployeeId = 1, WorkplaceId = 1, StatusId = 7 },
            new Order { OrderId = 8, CusName = "Nguyễn Thị Hồng", CusPhone = "0909000008", CusAddress = "67 Nguyễn Phong Sắc, Cầu Giấy, Hà Nội", ProductModel = "iPhone XR", ProductIMEI = "IMEI0000000008", ProductColor = "Vàng", ProductPassword = "6666", OrderNote = "Màn hình ám vàng, hiển thị màu sắc không chuẩn", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 27), EmployeeId = 2, WorkplaceId = 2, StatusId = 1 },
            new Order { OrderId = 9, CusName = "Trịnh Quốc Bảo", CusPhone = "0909000009", CusAddress = "21 Trung Kính, Cầu Giấy, Hà Nội", ProductModel = "Samsung Galaxy A52", ProductIMEI = "IMEI0000000009", ProductColor = "Đen", ProductPassword = "7777", OrderNote = "Camera sau bị mờ, không lấy nét được", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 450000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 28), EmployeeId = 3, WorkplaceId = 1, StatusId = 2 },
            new Order { OrderId = 10, CusName = "Lương Thu Hà", CusPhone = "0909000010", CusAddress = "88 Láng Hạ, Đống Đa, Hà Nội", ProductModel = "iPhone 14", ProductIMEI = "IMEI0000000010", ProductColor = "Tím", ProductPassword = "8888", OrderNote = "Vỡ kính lưng do rơi từ trên cao", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 1500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29), EmployeeId = 1, WorkplaceId = 2, StatusId = 3 },
            new Order { OrderId = 11, CusName = "Phan Tuấn Anh", CusPhone = "0909000011", CusAddress = "14 Nguyễn Chí Thanh, Đống Đa, Hà Nội", ProductModel = "iPhone XS", ProductIMEI = "IMEI0000000011", ProductColor = "Xám", ProductPassword = "9999", OrderNote = "Face ID không hoạt động sau khi rơi nước", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 900000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 30), EmployeeId = 2, WorkplaceId = 1, StatusId = 4 },
            new Order { OrderId = 12, CusName = "Ngô Thị Hạnh", CusPhone = "0909000012", CusAddress = "33 Lê Văn Lương, Thanh Xuân, Hà Nội", ProductModel = "Samsung Galaxy Z Flip", ProductIMEI = "IMEI0000000012", ProductColor = "Tím", ProductPassword = "1212", OrderNote = "Bản lề phát ra tiếng kêu khi gập mở máy", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 1100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31), EmployeeId = 3, WorkplaceId = 2, StatusId = 5 },
            new Order { OrderId = 13, CusName = "Đặng Văn Sơn", CusPhone = "0909000013", CusAddress = "90 Trường Chinh, Thanh Xuân, Hà Nội", ProductModel = "Realme C55", ProductIMEI = "IMEI0000000013", ProductColor = "Vàng", ProductPassword = "1313", OrderNote = "Máy bị đơ cảm ứng khi chơi game", ServiceName = "Vệ sinh", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 1), EmployeeId = 1, WorkplaceId = 1, StatusId = 6 },
            new Order { OrderId = 14, CusName = "Bùi Ngọc Linh", CusPhone = "0909000014", CusAddress = "5 Lý Thường Kiệt, Hoàn Kiếm, Hà Nội", ProductModel = "iPhone 8 Plus", ProductIMEI = "IMEI0000000014", ProductColor = "Vàng", ProductPassword = "1414", OrderNote = "Pin chai nặng, phần trăm pin nhảy liên tục", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 2, WorkplaceId = 2, StatusId = 7 },
            new Order { OrderId = 15, CusName = "Mai Quốc Khánh", CusPhone = "0909000015", CusAddress = "61 Nguyễn Xiển, Thanh Xuân, Hà Nội", ProductModel = "Oppo Reno 8", ProductIMEI = "IMEI0000000015", ProductColor = "Xanh", ProductPassword = "1515", OrderNote = "Máy bị nóng bất thường khi sạc pin", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 750000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 3, WorkplaceId = 1, StatusId = 1 },
            new Order { OrderId = 16, CusName = "Nguyễn Thị Thu", CusPhone = "0909000016", CusAddress = "120 Hồ Tùng Mậu, Bắc Từ Liêm, Hà Nội", ProductModel = "iPhone SE 2022", ProductIMEI = "IMEI0000000016", ProductColor = "Đen", ProductPassword = "1616", OrderNote = "Nút home bấm không ăn", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 480000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 1, WorkplaceId = 2, StatusId = 2 },
            new Order { OrderId = 17, CusName = "Tạ Văn Phúc", CusPhone = "0909000017", CusAddress = "7 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", ProductModel = "Samsung Galaxy Note 20", ProductIMEI = "IMEI0000000017", ProductColor = "Đồng", ProductPassword = "1717", OrderNote = "Bút S-Pen không nhận thao tác", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 850000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 2, WorkplaceId = 1, StatusId = 3 },
            new Order { OrderId = 18, CusName = "Lê Thị Phương", CusPhone = "0909000018", CusAddress = "42 Minh Khai, Hai Bà Trưng, Hà Nội", ProductModel = "Xiaomi Redmi Note 12", ProductIMEI = "IMEI0000000018", ProductColor = "Xanh", ProductPassword = "1818", OrderNote = "Máy bị mất sóng, không nhận SIM", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 900000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 3, WorkplaceId = 2, StatusId = 4 },
            new Order { OrderId = 19, CusName = "Nguyễn Văn Dũng", CusPhone = "0909000019", CusAddress = "15 Đại Cồ Việt, Hai Bà Trưng, Hà Nội", ProductModel = "iPhone 15 Pro", ProductIMEI = "IMEI0000000019", ProductColor = "Titan", ProductPassword = "1919", OrderNote = "Máy bị trầy viền và xước kính màn hình", ServiceName = "Bảo dưỡng", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 1, WorkplaceId = 1, StatusId = 5 },
            new Order { OrderId = 20, CusName = "Phạm Hải Yến", CusPhone = "0909000020", CusAddress = "73 Nguyễn Văn Cừ, Long Biên, Hà Nội", ProductModel = "Samsung Galaxy S24", ProductIMEI = "IMEI0000000020", ProductColor = "Bạc", ProductPassword = "2020", OrderNote = "Máy mới mua nhưng pin hao nhanh bất thường", ServiceName = "Kiểm tra", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 2, WorkplaceId = 2, StatusId = 6 }
            );


            // Seed OrderDetail
            modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderDetailId = 1, OrderId = 1, Name = "Thay pin iPhone 12 Pro chính hãng", Price = 350000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20) },
            new OrderDetail { OrderDetailId = 2, OrderId = 1, Name = "Vệ sinh mainboard và kiểm tra nguồn", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20) },
            new OrderDetail { OrderDetailId = 3, OrderId = 1, Name = "Công tháo lắp và test tổng thể", Price = 0, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20) },

            new OrderDetail { OrderDetailId = 4, OrderId = 2, Name = "Thay pin iPhone 13 dung lượng cao", Price = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 21) },

            new OrderDetail { OrderDetailId = 5, OrderId = 3, Name = "Thay màn hình Samsung Galaxy S22 AMOLED", Price = 950000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22) },
            new OrderDetail { OrderDetailId = 6, OrderId = 3, Name = "Dán cường lực chống trầy", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22) },
            new OrderDetail { OrderDetailId = 7, OrderId = 3, Name = "Kiểm tra và hiệu chỉnh màu màn hình", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22) },

            new OrderDetail { OrderDetailId = 8, OrderId = 4, Name = "Thay loa ngoài iPhone 11", Price = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 23) },

            new OrderDetail { OrderDetailId = 9, OrderId = 5, Name = "Cài lại ROM gốc Xiaomi 12", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24) },
            new OrderDetail { OrderDetailId = 10, OrderId = 5, Name = "Sao lưu dữ liệu khách hàng", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24) },
            new OrderDetail { OrderDetailId = 11, OrderId = 5, Name = "Kiểm tra lỗi phần cứng sau cài đặt", Price = 50000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24) },

            new OrderDetail { OrderDetailId = 12, OrderId = 6, Name = "Thay chân sạc Oppo A96", Price = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 25) },

            new OrderDetail { OrderDetailId = 13, OrderId = 7, Name = "Vệ sinh bụi bẩn bên trong máy", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26) },
            new OrderDetail { OrderDetailId = 14, OrderId = 7, Name = "Tra keo tản nhiệt mới cho CPU", Price = 50000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26) },
            new OrderDetail { OrderDetailId = 15, OrderId = 7, Name = "Reset máy và tối ưu hệ thống", Price = 50000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26) },

            new OrderDetail { OrderDetailId = 16, OrderId = 8, Name = "Hiệu chỉnh màu màn hình iPhone XR", Price = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 27) },

            new OrderDetail { OrderDetailId = 17, OrderId = 9, Name = "Thay camera sau Samsung Galaxy A52", Price = 450000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 28) },

            new OrderDetail { OrderDetailId = 18, OrderId = 10, Name = "Thay kính lưng iPhone 14", Price = 1100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29) },
            new OrderDetail { OrderDetailId = 19, OrderId = 10, Name = "Vệ sinh khung viền và camera", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29) },
            new OrderDetail { OrderDetailId = 20, OrderId = 10, Name = "Test chống bụi và hoàn thiện", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29) },

            new OrderDetail { OrderDetailId = 21, OrderId = 11, Name = "Sửa Face ID iPhone XS", Price = 900000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 30) },

            new OrderDetail { OrderDetailId = 22, OrderId = 12, Name = "Thay bản lề Samsung Z Flip", Price = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31) },
            new OrderDetail { OrderDetailId = 23, OrderId = 12, Name = "Bôi trơn bản lề và căn chỉnh", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31) },
            new OrderDetail { OrderDetailId = 24, OrderId = 12, Name = "Kiểm tra độ bền sau sửa chữa", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31) },

            new OrderDetail { OrderDetailId = 25, OrderId = 13, Name = "Vệ sinh và kiểm tra cảm ứng Realme C55", Price = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 1) },

            new OrderDetail { OrderDetailId = 26, OrderId = 14, Name = "Thay pin iPhone 8 Plus", Price = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetail { OrderDetailId = 27, OrderId = 15, Name = "Kiểm tra IC sạc Oppo Reno 8", Price = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetail { OrderDetailId = 28, OrderId = 15, Name = "Vệ sinh và thay keo tản nhiệt", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetail { OrderDetailId = 29, OrderId = 15, Name = "Test nhiệt độ và dòng sạc", Price = 250000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetail { OrderDetailId = 30, OrderId = 16, Name = "Thay nút Home iPhone SE 2022", Price = 480000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetail { OrderDetailId = 31, OrderId = 17, Name = "Sửa S-Pen Samsung Note 20", Price = 850000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetail { OrderDetailId = 32, OrderId = 18, Name = "Sửa IC sóng Xiaomi Redmi Note 12", Price = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetail { OrderDetailId = 33, OrderId = 18, Name = "Thay anten thu sóng", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetail { OrderDetailId = 34, OrderId = 18, Name = "Test SIM và sóng sau sửa", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetail { OrderDetailId = 35, OrderId = 19, Name = "Đánh bóng viền và kính iPhone 15 Pro", Price = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetail { OrderDetailId = 36, OrderId = 20, Name = "Kiểm tra pin và đo mức tiêu thụ Samsung S24", Price = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) }
            );


            // Seed OrderHistory
            modelBuilder.Entity<OrderHistory>().HasData(
            new OrderHistory { OrderHistoryId = 1, OrderId = 1, CusName = "Nguyễn Minh Quân", CusPhone = "0909000001", CusAddress = "12 Kim Mã, Ba Đình, Hà Nội", ProductModel = "iPhone 12 Pro", ProductIMEI = "IMEI0000000001", ProductColor = "Đen", ProductPassword = "1234", OrderNote = "Máy bị sập nguồn, không lên màn hình", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20), EmployeeId = 1, WorkplaceId = 1, StatusId = 1 },
            new OrderHistory { OrderHistoryId = 2, OrderId = 2, CusName = "Trần Thị Lan", CusPhone = "0909000002", CusAddress = "45 Dịch Vọng, Cầu Giấy, Hà Nội", ProductModel = "iPhone 13", ProductIMEI = "IMEI0000000002", ProductColor = "Trắng", ProductPassword = "5678", OrderNote = "Pin tụt nhanh, máy nóng bất thường", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 21), EmployeeId = 2, WorkplaceId = 1, StatusId = 2 },
            new OrderHistory { OrderHistoryId = 3, OrderId = 3, CusName = "Lê Hoàng Nam", CusPhone = "0909000003", CusAddress = "89 Xuân Thủy, Cầu Giấy, Hà Nội", ProductModel = "Samsung Galaxy S22", ProductIMEI = "IMEI0000000003", ProductColor = "Đen", ProductPassword = "1111", OrderNote = "Màn hình bị sọc xanh, chớp tắt", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 1200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22), EmployeeId = 3, WorkplaceId = 1, StatusId = 3 },
            new OrderHistory { OrderHistoryId = 4, OrderId = 4, CusName = "Phạm Quốc Huy", CusPhone = "0909000004", CusAddress = "102 Trần Duy Hưng, Cầu Giấy, Hà Nội", ProductModel = "iPhone 11", ProductIMEI = "IMEI0000000004", ProductColor = "Xanh", ProductPassword = "0000", OrderNote = "Loa ngoài rè, nghe nhỏ", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 23), EmployeeId = 2, WorkplaceId = 1, StatusId = 4 },
            new OrderHistory { OrderHistoryId = 5, OrderId = 5, CusName = "Vũ Thu Hà", CusPhone = "0909000005", CusAddress = "88 Nguyễn Phong Sắc, Cầu Giấy, Hà Nội", ProductModel = "Xiaomi 12", ProductIMEI = "IMEI0000000005", ProductColor = "Xanh dương", ProductPassword = "2222", OrderNote = "Máy treo logo, không vào được hệ điều hành", ServiceName = "Cài đặt", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 350000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24), EmployeeId = 1, WorkplaceId = 1, StatusId = 7 },
            new OrderHistory { OrderHistoryId = 6, OrderId = 6, CusName = "Đỗ Anh Tuấn", CusPhone = "0909000006", CusAddress = "17 Láng Hạ, Đống Đa, Hà Nội", ProductModel = "Oppo A96", ProductIMEI = "IMEI0000000006", ProductColor = "Đen", ProductPassword = "3333", OrderNote = "Không sạc được pin", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 25), EmployeeId = 2, WorkplaceId = 1, StatusId = 2 },
            new OrderHistory { OrderHistoryId = 7, OrderId = 7, CusName = "Ngô Thị Mai", CusPhone = "0909000007", CusAddress = "56 Hoàng Quốc Việt, Cầu Giấy, Hà Nội", ProductModel = "Samsung A73", ProductIMEI = "IMEI0000000007", ProductColor = "Trắng", ProductPassword = "4444", OrderNote = "Máy nóng bất thường khi sử dụng", ServiceName = "Vệ sinh", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 250000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26), EmployeeId = 3, WorkplaceId = 1, StatusId = 4 },
            new OrderHistory { OrderHistoryId = 8, OrderId = 8, CusName = "Bùi Văn Long", CusPhone = "0909000008", CusAddress = "21 Nguyễn Văn Huyên, Cầu Giấy, Hà Nội", ProductModel = "iPhone XR", ProductIMEI = "IMEI0000000008", ProductColor = "Đỏ", ProductPassword = "5555", OrderNote = "Màn hình hiển thị sai màu", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 27), EmployeeId = 1, WorkplaceId = 1, StatusId = 5 },
            new OrderHistory { OrderHistoryId = 9, OrderId = 9, CusName = "Hoàng Thị Vân", CusPhone = "0909000009", CusAddress = "99 Trung Kính, Cầu Giấy, Hà Nội", ProductModel = "Samsung Galaxy A52", ProductIMEI = "IMEI0000000009", ProductColor = "Xanh", ProductPassword = "6666", OrderNote = "Camera sau bị mờ, rung khi chụp", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 450000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 28), EmployeeId = 2, WorkplaceId = 1, StatusId = 6 },
            new OrderHistory { OrderHistoryId = 10, OrderId = 10, CusName = "Trịnh Đức Mạnh", CusPhone = "0909000010", CusAddress = "11 Nguyễn Khánh Toàn, Cầu Giấy, Hà Nội", ProductModel = "iPhone 14", ProductIMEI = "IMEI0000000010", ProductColor = "Tím", ProductPassword = "7777", OrderNote = "Vỡ kính lưng do rơi", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 1500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29), EmployeeId = 1, WorkplaceId = 1, StatusId = 7 },
            new OrderHistory { OrderHistoryId = 11, OrderId = 11, CusName = "Lưu Quốc Thái", CusPhone = "0909000011", CusAddress = "5 Phạm Hùng, Nam Từ Liêm, Hà Nội", ProductModel = "iPhone XS", ProductIMEI = "IMEI0000000011", ProductColor = "Vàng", ProductPassword = "8888", OrderNote = "Face ID không hoạt động", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 900000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 30), EmployeeId = 3, WorkplaceId = 1, StatusId = 4 },
            new OrderHistory { OrderHistoryId = 12, OrderId = 12, CusName = "Phan Thị Hồng", CusPhone = "0909000012", CusAddress = "28 Nguyễn Hoàng, Mỹ Đình, Hà Nội", ProductModel = "Samsung Z Flip", ProductIMEI = "IMEI0000000012", ProductColor = "Tím", ProductPassword = "9999", OrderNote = "Bản lề gập phát tiếng kêu", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 1100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31), EmployeeId = 2, WorkplaceId = 1, StatusId = 2 },
            new OrderHistory { OrderHistoryId = 13, OrderId = 13, CusName = "Nguyễn Văn Phúc", CusPhone = "0909000013", CusAddress = "67 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", ProductModel = "Realme C55", ProductIMEI = "IMEI0000000013", ProductColor = "Đen", ProductPassword = "1010", OrderNote = "Cảm ứng lúc được lúc không", ServiceName = "Vệ sinh", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 1), EmployeeId = 1, WorkplaceId = 1, StatusId = 1 },
            new OrderHistory { OrderHistoryId = 14, OrderId = 14, CusName = "Đặng Thị Thúy", CusPhone = "0909000014", CusAddress = "39 Hoàng Hoa Thám, Ba Đình, Hà Nội", ProductModel = "iPhone 8 Plus", ProductIMEI = "IMEI0000000014", ProductColor = "Vàng hồng", ProductPassword = "2020", OrderNote = "Pin chai, tắt nguồn đột ngột", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 3, WorkplaceId = 1, StatusId = 4 },
            new OrderHistory { OrderHistoryId = 15, OrderId = 15, CusName = "Mai Quốc Đạt", CusPhone = "0909000015", CusAddress = "74 Trần Bình, Mỹ Đình, Hà Nội", ProductModel = "Oppo Reno 8", ProductIMEI = "IMEI0000000015", ProductColor = "Xanh lá", ProductPassword = "3030", OrderNote = "Máy sạc chập chờn, nóng khu vực chân sạc", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 750000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 2, WorkplaceId = 1, StatusId = 2 },
            new OrderHistory { OrderHistoryId = 16, OrderId = 16, CusName = "Ngô Văn Khánh", CusPhone = "0909000016", CusAddress = "9 Trần Quốc Hoàn, Cầu Giấy, Hà Nội", ProductModel = "iPhone SE 2022", ProductIMEI = "IMEI0000000016", ProductColor = "Trắng", ProductPassword = "4040", OrderNote = "Nút Home bị liệt", ServiceName = "Sửa chữa", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 480000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 1, WorkplaceId = 1, StatusId = 4 },
            new OrderHistory { OrderHistoryId = 17, OrderId = 17, CusName = "Phạm Thế Anh", CusPhone = "0909000017", CusAddress = "101 Nguyễn Trãi, Thanh Xuân, Hà Nội", ProductModel = "Samsung Note 20", ProductIMEI = "IMEI0000000017", ProductColor = "Đồng", ProductPassword = "5050", OrderNote = "S-Pen không nhận, lag khi viết", ServiceName = "Sửa chữa", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 850000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 2, WorkplaceId = 1, StatusId = 3 },
            new OrderHistory { OrderHistoryId = 18, OrderId = 18, CusName = "Võ Thị Yến", CusPhone = "0909000018", CusAddress = "15 Lê Đức Thọ, Nam Từ Liêm, Hà Nội", ProductModel = "Xiaomi Redmi Note 12", ProductIMEI = "IMEI0000000018", ProductColor = "Xanh dương", ProductPassword = "6060", OrderNote = "Máy mất sóng, không nhận SIM", ServiceName = "Sửa chữa", ServiceLevel = "Hỏa tốc", Technician = "Nguyễn Văn A", TotalAmount = 900000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 3, WorkplaceId = 1, StatusId = 2 },
            new OrderHistory { OrderHistoryId = 19, OrderId = 19, CusName = "Đinh Văn Toàn", CusPhone = "0909000019", CusAddress = "66 Võ Chí Công, Tây Hồ, Hà Nội", ProductModel = "iPhone 15 Pro", ProductIMEI = "IMEI0000000019", ProductColor = "Titan xám", ProductPassword = "7070", OrderNote = "Khung viền trầy xước nhiều", ServiceName = "Vệ sinh", ServiceLevel = "Tiêu chuẩn", Technician = "Nguyễn Văn A", TotalAmount = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 1, WorkplaceId = 1, StatusId = 7 },
            new OrderHistory { OrderHistoryId = 20, OrderId = 20, CusName = "Lương Thị Hạnh", CusPhone = "0909000020", CusAddress = "120 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", ProductModel = "Samsung Galaxy S24", ProductIMEI = "IMEI0000000020", ProductColor = "Đen", ProductPassword = "8080", OrderNote = "Pin tụt nhanh dù không sử dụng", ServiceName = "Kiểm tra", ServiceLevel = "Nhanh", Technician = "Nguyễn Văn A", TotalAmount = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2), EmployeeId = 2, WorkplaceId = 1, StatusId = 1 }
            );



            // Seed OrderDetailHistory
            modelBuilder.Entity<OrderDetailHistory>().HasData(
            new OrderDetailHistory { OrderDetailHistoryId = 1, OrderDetailId = 1, OrderId = 1, Name = "Thay pin iPhone 12 Pro chính hãng", Price = 350000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20) },
            new OrderDetailHistory { OrderDetailHistoryId = 2, OrderDetailId = 2, OrderId = 1, Name = "Vệ sinh mainboard và kiểm tra nguồn", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20) },
            new OrderDetailHistory { OrderDetailHistoryId = 3, OrderDetailId = 3, OrderId = 1, Name = "Công tháo lắp và test tổng thể", Price = 0, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 20) },

            new OrderDetailHistory { OrderDetailHistoryId = 4, OrderDetailId = 4, OrderId = 2, Name = "Thay pin iPhone 13 dung lượng cao", Price = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 21) },

            new OrderDetailHistory { OrderDetailHistoryId = 5, OrderDetailId = 5, OrderId = 3, Name = "Thay màn hình Samsung Galaxy S22 AMOLED", Price = 950000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22) },
            new OrderDetailHistory { OrderDetailHistoryId = 6, OrderDetailId = 6, OrderId = 3, Name = "Dán cường lực chống trầy", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22) },
            new OrderDetailHistory { OrderDetailHistoryId = 7, OrderDetailId = 7, OrderId = 3, Name = "Kiểm tra và hiệu chỉnh màu màn hình", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 22) },

            new OrderDetailHistory { OrderDetailHistoryId = 8, OrderDetailId = 8, OrderId = 4, Name = "Thay loa ngoài iPhone 11", Price = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 23) },

            new OrderDetailHistory { OrderDetailHistoryId = 9, OrderDetailId = 9, OrderId = 5, Name = "Cài lại ROM gốc Xiaomi 12", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24) },
            new OrderDetailHistory { OrderDetailHistoryId = 10, OrderDetailId = 10, OrderId = 5, Name = "Sao lưu dữ liệu khách hàng", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24) },
            new OrderDetailHistory { OrderDetailHistoryId = 11, OrderDetailId = 11, OrderId = 5, Name = "Kiểm tra lỗi phần cứng sau cài đặt", Price = 50000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 24) },

            new OrderDetailHistory { OrderDetailHistoryId = 12, OrderDetailId = 12, OrderId = 6, Name = "Thay chân sạc Oppo A96", Price = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 25) },

            new OrderDetailHistory { OrderDetailHistoryId = 13, OrderDetailId = 13, OrderId = 7, Name = "Vệ sinh bụi bẩn bên trong máy", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26) },
            new OrderDetailHistory { OrderDetailHistoryId = 14, OrderDetailId = 14, OrderId = 7, Name = "Tra keo tản nhiệt mới cho CPU", Price = 50000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26) },
            new OrderDetailHistory { OrderDetailHistoryId = 15, OrderDetailId = 15, OrderId = 7, Name = "Reset máy và tối ưu hệ thống", Price = 50000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 26) },

            new OrderDetailHistory { OrderDetailHistoryId = 16, OrderDetailId = 16, OrderId = 8, Name = "Hiệu chỉnh màu màn hình iPhone XR", Price = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 27) },

            new OrderDetailHistory { OrderDetailHistoryId = 17, OrderDetailId = 17, OrderId = 9, Name = "Thay camera sau Samsung Galaxy A52", Price = 450000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 28) },

            new OrderDetailHistory { OrderDetailHistoryId = 18, OrderDetailId = 18, OrderId = 10, Name = "Thay kính lưng iPhone 14", Price = 1100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29) },
            new OrderDetailHistory { OrderDetailHistoryId = 19, OrderDetailId = 19, OrderId = 10, Name = "Vệ sinh khung viền và camera", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29) },
            new OrderDetailHistory { OrderDetailHistoryId = 20, OrderDetailId = 20, OrderId = 10, Name = "Test chống bụi và hoàn thiện", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 29) },

            new OrderDetailHistory { OrderDetailHistoryId = 21, OrderDetailId = 21, OrderId = 11, Name = "Sửa Face ID iPhone XS", Price = 900000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 30) },

            new OrderDetailHistory { OrderDetailHistoryId = 22, OrderDetailId = 22, OrderId = 12, Name = "Thay bản lề Samsung Z Flip", Price = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31) },
            new OrderDetailHistory { OrderDetailHistoryId = 23, OrderDetailId = 23, OrderId = 12, Name = "Bôi trơn bản lề và căn chỉnh", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31) },
            new OrderDetailHistory { OrderDetailHistoryId = 24, OrderDetailId = 24, OrderId = 12, Name = "Kiểm tra độ bền sau sửa chữa", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 1, 31) },

            new OrderDetailHistory { OrderDetailHistoryId = 25, OrderDetailId = 25, OrderId = 13, Name = "Vệ sinh và kiểm tra cảm ứng Realme C55", Price = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 1) },

            new OrderDetailHistory { OrderDetailHistoryId = 26, OrderDetailId = 26, OrderId = 14, Name = "Thay pin iPhone 8 Plus", Price = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetailHistory { OrderDetailHistoryId = 27, OrderDetailId = 27, OrderId = 15, Name = "Kiểm tra IC sạc Oppo Reno 8", Price = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetailHistory { OrderDetailHistoryId = 28, OrderDetailId = 28, OrderId = 15, Name = "Vệ sinh và thay keo tản nhiệt", Price = 200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetailHistory { OrderDetailHistoryId = 29, OrderDetailId = 29, OrderId = 15, Name = "Test nhiệt độ và dòng sạc", Price = 250000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetailHistory { OrderDetailHistoryId = 30, OrderDetailId = 30, OrderId = 16, Name = "Thay nút Home iPhone SE 2022", Price = 480000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetailHistory { OrderDetailHistoryId = 31, OrderDetailId = 31, OrderId = 17, Name = "Sửa S-Pen Samsung Note 20", Price = 850000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetailHistory { OrderDetailHistoryId = 32, OrderDetailId = 32, OrderId = 18, Name = "Sửa IC sóng Xiaomi Redmi Note 12", Price = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetailHistory { OrderDetailHistoryId = 33, OrderDetailId = 33, OrderId = 18, Name = "Thay anten thu sóng", Price = 150000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },
            new OrderDetailHistory { OrderDetailHistoryId = 34, OrderDetailId = 34, OrderId = 18, Name = "Test SIM và sóng sau sửa", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetailHistory { OrderDetailHistoryId = 35, OrderDetailId = 35, OrderId = 19, Name = "Đánh bóng viền và kính iPhone 15 Pro", Price = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) },

            new OrderDetailHistory { OrderDetailHistoryId = 36, OrderDetailId = 36, OrderId = 20, Name = "Kiểm tra pin và đo mức tiêu thụ Samsung S24", Price = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2026, 2, 2) }
            );
        }
    }
}
