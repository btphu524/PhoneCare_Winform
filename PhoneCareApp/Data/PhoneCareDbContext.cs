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
        }
    }
}
