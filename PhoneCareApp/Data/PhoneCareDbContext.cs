using Microsoft.EntityFrameworkCore;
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
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=PhoneCareDB;Trusted_Connection=True;TrustServerCertificate=True"
                );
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

                o.Property(x => x.ProductIMEI)
                    .HasMaxLength(50);

                o.Property(x => x.ProductPassword)
                    .HasMaxLength(50);

                o.Property(x => x.TotalAmount)
                    .HasPrecision(18, 2);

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
                    .HasForeignKey(x => x.StatusId);

                o.HasOne(x => x.ServiceLevel)
                    .WithMany()
                    .HasForeignKey(x => x.ServiceLevelId);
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

                d.HasOne(x => x.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                d.HasOne(x => x.Service)
                    .WithMany()
                    .HasForeignKey(x => x.ServiceId);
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
            });

            modelBuilder.Entity<OrderDetailHistory>()
                .HasKey(x => x.OrderDetailHistoryId);






            // Seed Workplace
            modelBuilder.Entity<Workplace>().HasData(
                new Workplace
                {
                    WorkplaceId = 1,
                    Code = "BĐ",
                    Name = "Chi nhánh Ba Đình",
                    Address = "123 Kim Mã, Ba Đình",
                    HomePhone = "0281111111",
                    Hotline = "0909000001",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                },
                new Workplace
                {
                    WorkplaceId = 2,
                    Code = "CG",
                    Name = "Chi nhánh Cầu Giấy",
                    Address = "456 Dịch Vọng, Cầu Giấy",
                    HomePhone = "0282222222",
                    Hotline = "0909000002",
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
                    FullName = "Trần Thị B",
                    Username = "staff02",
                    Password = "123456",
                    Email = "staff02@phonecare.com",
                    Phone = "0909345678",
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
                new Order { OrderId = 1, CusName = "Nguyễn Văn A", CusPhone = "0900000001", CusAddress = "Q1 HCM", ProductModel = "iPhone 13", ProductIMEI = "IMEI001", ProductColor = "Đen", ProductPassword = "1111", OrderNote = "Vỡ màn hình", TotalAmount = 1500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 1), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 2 },
                new Order { OrderId = 2, CusName = "Trần Văn B", CusPhone = "0900000002", CusAddress = "Q3 HCM", ProductModel = "Samsung S21", ProductIMEI = "IMEI002", ProductColor = "Trắng", ProductPassword = "2222", OrderNote = "Pin yếu", TotalAmount = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 2), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 1 },
                new Order { OrderId = 3, CusName = "Lê Văn C", CusPhone = "0900000003", CusAddress = "Q5 HCM", ProductModel = "iPhone 12", ProductIMEI = "IMEI003", ProductColor = "Xanh", ProductPassword = "3333", OrderNote = "Không lên nguồn", TotalAmount = 2000000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 3 },
                new Order { OrderId = 4, CusName = "Phạm Thị D", CusPhone = "0900000004", CusAddress = "Q7 HCM", ProductModel = "Xiaomi Mi 11", ProductIMEI = "IMEI004", ProductColor = "Đen", ProductPassword = "4444", OrderNote = "Loa rè", TotalAmount = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 4), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 1 },
                new Order { OrderId = 5, CusName = "Ngô Văn E", CusPhone = "0900000005", CusAddress = "Q10 HCM", ProductModel = "Oppo Reno 6", ProductIMEI = "IMEI005", ProductColor = "Bạc", ProductPassword = "5555", OrderNote = "Vỡ kính lưng", TotalAmount = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 5), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 2 },

                new Order { OrderId = 6, CusName = "Đặng Văn F", CusPhone = "0900000006", CusAddress = "Q8 HCM", ProductModel = "iPhone X", ProductIMEI = "IMEI006", ProductColor = "Xám", ProductPassword = "6666", OrderNote = "Thay pin", TotalAmount = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 6), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 1 },
                new Order { OrderId = 7, CusName = "Võ Thị G", CusPhone = "0900000007", CusAddress = "Q4 HCM", ProductModel = "Samsung A52", ProductIMEI = "IMEI007", ProductColor = "Xanh", ProductPassword = "7777", OrderNote = "Mất sóng", TotalAmount = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 7), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 2 },
                new Order { OrderId = 8, CusName = "Huỳnh Văn H", CusPhone = "0900000008", CusAddress = "Q6 HCM", ProductModel = "Realme 8", ProductIMEI = "IMEI008", ProductColor = "Đen", ProductPassword = "8888", OrderNote = "Sạc không vào", TotalAmount = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 8), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 1 },
                new Order { OrderId = 9, CusName = "Phan Văn I", CusPhone = "0900000009", CusAddress = "Q11 HCM", ProductModel = "iPhone 11", ProductIMEI = "IMEI009", ProductColor = "Trắng", ProductPassword = "9999", OrderNote = "FaceID lỗi", TotalAmount = 1200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 9), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 3 },
                new Order { OrderId = 10, CusName = "Mai Thị K", CusPhone = "0900000010", CusAddress = "Q12 HCM", ProductModel = "Vivo Y20", ProductIMEI = "IMEI010", ProductColor = "Xanh", ProductPassword = "1010", OrderNote = "Loạn cảm ứng", TotalAmount = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 10), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 2 },

                new Order { OrderId = 11, CusName = "Bùi Văn L", CusPhone = "0900000011", CusAddress = "Tân Bình", ProductModel = "iPhone 14", ProductIMEI = "IMEI011", ProductColor = "Tím", ProductPassword = "1110", OrderNote = "Vỡ màn hình", TotalAmount = 2200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 11), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 3 },
                new Order { OrderId = 12, CusName = "Đỗ Thị M", CusPhone = "0900000012", CusAddress = "Bình Thạnh", ProductModel = "Samsung S23", ProductIMEI = "IMEI012", ProductColor = "Kem", ProductPassword = "1212", OrderNote = "Máy nóng", TotalAmount = 1000000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 12), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 2 },
                new Order { OrderId = 13, CusName = "Tạ Văn N", CusPhone = "0900000013", CusAddress = "Gò Vấp", ProductModel = "Nokia 8.3", ProductIMEI = "IMEI013", ProductColor = "Xanh", ProductPassword = "1313", OrderNote = "Không nhận SIM", TotalAmount = 750000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 13), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 1 },
                new Order { OrderId = 14, CusName = "Hồ Văn O", CusPhone = "0900000014", CusAddress = "Thủ Đức", ProductModel = "iPhone XR", ProductIMEI = "IMEI014", ProductColor = "Đỏ", ProductPassword = "1414", OrderNote = "Mất mic", TotalAmount = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 14), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 1 },
                new Order { OrderId = 15, CusName = "Lý Thị P", CusPhone = "0900000015", CusAddress = "Q9 HCM", ProductModel = "Oppo A95", ProductIMEI = "IMEI015", ProductColor = "Đen", ProductPassword = "1515", OrderNote = "Vào nước", TotalAmount = 1300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 15), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 3 }
            );

            // Seed OrderDetail
            modelBuilder.Entity<OrderDetail>().HasData(
                // Order 1
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ServiceId = 1, Name = "Thay màn hình", Price = 1400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 1) },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 1) },

                // Order 2
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ServiceId = 2, Name = "Thay pin", Price = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 2) },

                // Order 3
                new OrderDetail { OrderDetailId = 4, OrderId = 3, ServiceId = 3, Name = "Sửa main", Price = 1600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3) },
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ServiceId = 2, Name = "Thay pin", Price = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3) },
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3) },

                // Order 4
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ServiceId = 2, Name = "Thay loa", Price = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 4) },

                // Order 5
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ServiceId = 1, Name = "Thay kính lưng", Price = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 5) },

                // Order 6
                new OrderDetail { OrderDetailId = 9, OrderId = 6, ServiceId = 2, Name = "Thay pin", Price = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 6) },

                // Order 7
                new OrderDetail { OrderDetailId = 10, OrderId = 7, ServiceId = 3, Name = "Sửa sóng", Price = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 7) },
                new OrderDetail { OrderDetailId = 11, OrderId = 7, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 7) },

                // Order 8
                new OrderDetail { OrderDetailId = 12, OrderId = 8, ServiceId = 2, Name = "Sửa chân sạc", Price = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 8) },

                // Order 9
                new OrderDetail { OrderDetailId = 13, OrderId = 9, ServiceId = 3, Name = "Sửa FaceID", Price = 1200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 9) },

                // Order 10
                new OrderDetail { OrderDetailId = 14, OrderId = 10, ServiceId = 1, Name = "Thay màn hình", Price = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 10) },

                // Order 11
                new OrderDetail { OrderDetailId = 15, OrderId = 11, ServiceId = 1, Name = "Thay màn hình", Price = 2100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 11) },
                new OrderDetail { OrderDetailId = 16, OrderId = 11, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 11) },

                // Order 12
                new OrderDetail { OrderDetailId = 17, OrderId = 12, ServiceId = 3, Name = "Xử lý nhiệt", Price = 1000000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 12) },

                // Order 13
                new OrderDetail { OrderDetailId = 18, OrderId = 13, ServiceId = 3, Name = "Sửa SIM", Price = 750000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 13) },

                // Order 14
                new OrderDetail { OrderDetailId = 19, OrderId = 14, ServiceId = 2, Name = "Thay mic", Price = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 14) },

                // Order 15
                new OrderDetail { OrderDetailId = 20, OrderId = 15, ServiceId = 3, Name = "Xử lý nước", Price = 1300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 15) }
            );

            // Seed OrderHistory
            modelBuilder.Entity<OrderHistory>().HasData(
                new OrderHistory { OrderHistoryId = 1, OrderId = 1, CusName = "Nguyễn Văn A", CusPhone = "0900000001", CusAddress = "Q1 HCM", ProductModel = "iPhone 13", ProductIMEI = "IMEI001", ProductColor = "Đen", ProductPassword = "1111", OrderNote = "Vỡ màn hình", TotalAmount = 1500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 1), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 2 },
                new OrderHistory { OrderHistoryId = 2, OrderId = 2, CusName = "Trần Văn B", CusPhone = "0900000002", CusAddress = "Q3 HCM", ProductModel = "Samsung S21", ProductIMEI = "IMEI002", ProductColor = "Trắng", ProductPassword = "2222", OrderNote = "Pin yếu", TotalAmount = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 2), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 1 },
                new OrderHistory { OrderHistoryId = 3, OrderId = 3, CusName = "Lê Văn C", CusPhone = "0900000003", CusAddress = "Q5 HCM", ProductModel = "iPhone 12", ProductIMEI = "IMEI003", ProductColor = "Xanh", ProductPassword = "3333", OrderNote = "Không lên nguồn", TotalAmount = 2000000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 3 },
                new OrderHistory { OrderHistoryId = 4, OrderId = 4, CusName = "Phạm Thị D", CusPhone = "0900000004", CusAddress = "Q7 HCM", ProductModel = "Xiaomi Mi 11", ProductIMEI = "IMEI004", ProductColor = "Đen", ProductPassword = "4444", OrderNote = "Loa rè", TotalAmount = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 4), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 1 },
                new OrderHistory { OrderHistoryId = 5, OrderId = 5, CusName = "Ngô Văn E", CusPhone = "0900000005", CusAddress = "Q10 HCM", ProductModel = "Oppo Reno 6", ProductIMEI = "IMEI005", ProductColor = "Bạc", ProductPassword = "5555", OrderNote = "Vỡ kính lưng", TotalAmount = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 5), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 2 },

                new OrderHistory { OrderHistoryId = 6, OrderId = 6, CusName = "Đặng Văn F", CusPhone = "0900000006", CusAddress = "Q8 HCM", ProductModel = "iPhone X", ProductIMEI = "IMEI006", ProductColor = "Xám", ProductPassword = "6666", OrderNote = "Thay pin", TotalAmount = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 6), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 1 },
                new OrderHistory { OrderHistoryId = 7, OrderId = 7, CusName = "Võ Thị G", CusPhone = "0900000007", CusAddress = "Q4 HCM", ProductModel = "Samsung A52", ProductIMEI = "IMEI007", ProductColor = "Xanh", ProductPassword = "7777", OrderNote = "Mất sóng", TotalAmount = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 7), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 2 },
                new OrderHistory { OrderHistoryId = 8, OrderId = 8, CusName = "Huỳnh Văn H", CusPhone = "0900000008", CusAddress = "Q6 HCM", ProductModel = "Realme 8", ProductIMEI = "IMEI008", ProductColor = "Đen", ProductPassword = "8888", OrderNote = "Sạc không vào", TotalAmount = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 8), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 1 },
                new OrderHistory { OrderHistoryId = 9, OrderId = 9, CusName = "Phan Văn I", CusPhone = "0900000009", CusAddress = "Q11 HCM", ProductModel = "iPhone 11", ProductIMEI = "IMEI009", ProductColor = "Trắng", ProductPassword = "9999", OrderNote = "FaceID lỗi", TotalAmount = 1200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 9), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 3 },
                new OrderHistory { OrderHistoryId = 10, OrderId = 10, CusName = "Mai Thị K", CusPhone = "0900000010", CusAddress = "Q12 HCM", ProductModel = "Vivo Y20", ProductIMEI = "IMEI010", ProductColor = "Xanh", ProductPassword = "1010", OrderNote = "Loạn cảm ứng", TotalAmount = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 10), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 2 },

                new OrderHistory { OrderHistoryId = 11, OrderId = 11, CusName = "Bùi Văn L", CusPhone = "0900000011", CusAddress = "Tân Bình", ProductModel = "iPhone 14", ProductIMEI = "IMEI011", ProductColor = "Tím", ProductPassword = "1110", OrderNote = "Vỡ màn hình", TotalAmount = 2200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 11), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 3 },
                new OrderHistory { OrderHistoryId = 12, OrderId = 12, CusName = "Đỗ Thị M", CusPhone = "0900000012", CusAddress = "Bình Thạnh", ProductModel = "Samsung S23", ProductIMEI = "IMEI012", ProductColor = "Kem", ProductPassword = "1212", OrderNote = "Máy nóng", TotalAmount = 1000000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 12), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 2 },
                new OrderHistory { OrderHistoryId = 13, OrderId = 13, CusName = "Tạ Văn N", CusPhone = "0900000013", CusAddress = "Gò Vấp", ProductModel = "Nokia 8.3", ProductIMEI = "IMEI013", ProductColor = "Xanh", ProductPassword = "1313", OrderNote = "Không nhận SIM", TotalAmount = 750000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 13), EmployeeId = 1, WorkplaceId = 1, StatusId = 3, ServiceLevelId = 1 },
                new OrderHistory { OrderHistoryId = 14, OrderId = 14, CusName = "Hồ Văn O", CusPhone = "0900000014", CusAddress = "Thủ Đức", ProductModel = "iPhone XR", ProductIMEI = "IMEI014", ProductColor = "Đỏ", ProductPassword = "1414", OrderNote = "Mất mic", TotalAmount = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 14), EmployeeId = 1, WorkplaceId = 1, StatusId = 1, ServiceLevelId = 1 },
                new OrderHistory { OrderHistoryId = 15, OrderId = 15, CusName = "Lý Thị P", CusPhone = "0900000015", CusAddress = "Q9 HCM", ProductModel = "Oppo A95", ProductIMEI = "IMEI015", ProductColor = "Đen", ProductPassword = "1515", OrderNote = "Vào nước", TotalAmount = 1300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 15), EmployeeId = 1, WorkplaceId = 1, StatusId = 2, ServiceLevelId = 3 }
            );

            // Seed OrderDetailHistory
            modelBuilder.Entity<OrderDetailHistory>().HasData(
                new OrderDetailHistory { OrderDetailHistoryId = 1, OrderDetailId = 1, OrderId = 1, ServiceId = 1, Name = "Thay màn hình", Price = 1400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 1) },
                new OrderDetailHistory { OrderDetailHistoryId = 2, OrderDetailId = 2, OrderId = 1, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 1) },

                new OrderDetailHistory { OrderDetailHistoryId = 3, OrderDetailId = 3, OrderId = 2, ServiceId = 2, Name = "Thay pin", Price = 800000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 2) },

                new OrderDetailHistory { OrderDetailHistoryId = 4, OrderDetailId = 4, OrderId = 3, ServiceId = 3, Name = "Sửa main", Price = 1600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3) },
                new OrderDetailHistory { OrderDetailHistoryId = 5, OrderDetailId = 5, OrderId = 3, ServiceId = 2, Name = "Thay pin", Price = 300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3) },
                new OrderDetailHistory { OrderDetailHistoryId = 6, OrderDetailId = 6, OrderId = 3, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 3) },

                new OrderDetailHistory { OrderDetailHistoryId = 7, OrderDetailId = 7, OrderId = 4, ServiceId = 2, Name = "Thay loa", Price = 600000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 4) },
                new OrderDetailHistory { OrderDetailHistoryId = 8, OrderDetailId = 8, OrderId = 5, ServiceId = 1, Name = "Thay kính lưng", Price = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 5) },
                new OrderDetailHistory { OrderDetailHistoryId = 9, OrderDetailId = 9, OrderId = 6, ServiceId = 2, Name = "Thay pin", Price = 500000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 6) },

                new OrderDetailHistory { OrderDetailHistoryId = 10, OrderDetailId = 10, OrderId = 7, ServiceId = 3, Name = "Sửa sóng", Price = 700000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 7) },
                new OrderDetailHistory { OrderDetailHistoryId = 11, OrderDetailId = 11, OrderId = 7, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 7) },

                new OrderDetailHistory { OrderDetailHistoryId = 12, OrderDetailId = 12, OrderId = 8, ServiceId = 2, Name = "Sửa chân sạc", Price = 400000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 8) },
                new OrderDetailHistory { OrderDetailHistoryId = 13, OrderDetailId = 13, OrderId = 9, ServiceId = 3, Name = "Sửa FaceID", Price = 1200000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 9) },
                new OrderDetailHistory { OrderDetailHistoryId = 14, OrderDetailId = 14, OrderId = 10, ServiceId = 1, Name = "Thay màn hình", Price = 650000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 10) },

                new OrderDetailHistory { OrderDetailHistoryId = 15, OrderDetailId = 15, OrderId = 11, ServiceId = 1, Name = "Thay màn hình", Price = 2100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 11) },
                new OrderDetailHistory { OrderDetailHistoryId = 16, OrderDetailId = 16, OrderId = 11, ServiceId = 4, Name = "Vệ sinh máy", Price = 100000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 11) },

                new OrderDetailHistory { OrderDetailHistoryId = 17, OrderDetailId = 17, OrderId = 12, ServiceId = 3, Name = "Xử lý nhiệt", Price = 1000000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 12) },
                new OrderDetailHistory { OrderDetailHistoryId = 18, OrderDetailId = 18, OrderId = 13, ServiceId = 3, Name = "Sửa SIM", Price = 750000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 13) },
                new OrderDetailHistory { OrderDetailHistoryId = 19, OrderDetailId = 19, OrderId = 14, ServiceId = 2, Name = "Thay mic", Price = 550000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 14) },
                new OrderDetailHistory { OrderDetailHistoryId = 20, OrderDetailId = 20, OrderId = 15, ServiceId = 3, Name = "Xử lý nước", Price = 1300000, CreatedBy = "admin", ModifyBy = "admin", DateCreated = new DateTime(2025, 1, 15) }
            );
        }
    }
}
