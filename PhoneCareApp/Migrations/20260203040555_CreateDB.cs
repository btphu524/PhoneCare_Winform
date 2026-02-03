using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PhoneCareApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderDetailHistories",
                columns: table => new
                {
                    OrderDetailHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDetailId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifyBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DateModify = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetailHistories", x => x.OrderDetailHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "OrderHistories",
                columns: table => new
                {
                    OrderHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    CusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CusPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CusAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductModel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductIMEI = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderNote = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Technician = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifyBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DateModify = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    WorkplaceId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderHistories", x => x.OrderHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "ServiceLevels",
                columns: table => new
                {
                    ServiceLevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LevelName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExtraPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceLevels", x => x.ServiceLevelId);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.ServiceId);
                });

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "Workplaces",
                columns: table => new
                {
                    WorkplaceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HomePhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Hotline = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workplaces", x => x.WorkplaceId);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WorkplaceId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_Employees_Workplaces_WorkplaceId",
                        column: x => x.WorkplaceId,
                        principalTable: "Workplaces",
                        principalColumn: "WorkplaceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CusName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CusPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CusAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ProductModel = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ProductIMEI = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductColor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductPassword = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrderNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ServiceName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ServiceLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Technician = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifyBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DateModify = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    WorkplaceId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Statuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Statuses",
                        principalColumn: "StatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Workplaces_WorkplaceId",
                        column: x => x.WorkplaceId,
                        principalTable: "Workplaces",
                        principalColumn: "WorkplaceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifyBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DateModify = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "OrderDetailHistories",
                columns: new[] { "OrderDetailHistoryId", "CreatedBy", "DateCreated", "DateModify", "ModifyBy", "Name", "OrderDetailId", "OrderId", "Price" },
                values: new object[,]
                {
                    { 1, "admin", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin iPhone 12 Pro chính hãng", 1, 1, 350000m },
                    { 2, "admin", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh mainboard và kiểm tra nguồn", 2, 1, 150000m },
                    { 3, "admin", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Công tháo lắp và test tổng thể", 3, 1, 0m },
                    { 4, "admin", new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin iPhone 13 dung lượng cao", 4, 2, 650000m },
                    { 5, "admin", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình Samsung Galaxy S22 AMOLED", 5, 3, 950000m },
                    { 6, "admin", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Dán cường lực chống trầy", 6, 3, 150000m },
                    { 7, "admin", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra và hiệu chỉnh màu màn hình", 7, 3, 100000m },
                    { 8, "admin", new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay loa ngoài iPhone 11", 8, 4, 400000m },
                    { 9, "admin", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Cài lại ROM gốc Xiaomi 12", 9, 5, 200000m },
                    { 10, "admin", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sao lưu dữ liệu khách hàng", 10, 5, 100000m },
                    { 11, "admin", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra lỗi phần cứng sau cài đặt", 11, 5, 50000m },
                    { 12, "admin", new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay chân sạc Oppo A96", 12, 6, 700000m },
                    { 13, "admin", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh bụi bẩn bên trong máy", 13, 7, 150000m },
                    { 14, "admin", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Tra keo tản nhiệt mới cho CPU", 14, 7, 50000m },
                    { 15, "admin", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Reset máy và tối ưu hệ thống", 15, 7, 50000m },
                    { 16, "admin", new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Hiệu chỉnh màu màn hình iPhone XR", 16, 8, 800000m },
                    { 17, "admin", new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay camera sau Samsung Galaxy A52", 17, 9, 450000m },
                    { 18, "admin", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay kính lưng iPhone 14", 18, 10, 1100000m },
                    { 19, "admin", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh khung viền và camera", 19, 10, 200000m },
                    { 20, "admin", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Test chống bụi và hoàn thiện", 20, 10, 200000m },
                    { 21, "admin", new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa Face ID iPhone XS", 21, 11, 900000m },
                    { 22, "admin", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay bản lề Samsung Z Flip", 22, 12, 800000m },
                    { 23, "admin", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Bôi trơn bản lề và căn chỉnh", 23, 12, 200000m },
                    { 24, "admin", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra độ bền sau sửa chữa", 24, 12, 100000m },
                    { 25, "admin", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh và kiểm tra cảm ứng Realme C55", 25, 13, 300000m },
                    { 26, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin iPhone 8 Plus", 26, 14, 550000m },
                    { 27, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra IC sạc Oppo Reno 8", 27, 15, 300000m },
                    { 28, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh và thay keo tản nhiệt", 28, 15, 200000m },
                    { 29, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Test nhiệt độ và dòng sạc", 29, 15, 250000m },
                    { 30, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay nút Home iPhone SE 2022", 30, 16, 480000m },
                    { 31, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa S-Pen Samsung Note 20", 31, 17, 850000m },
                    { 32, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa IC sóng Xiaomi Redmi Note 12", 32, 18, 650000m },
                    { 33, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay anten thu sóng", 33, 18, 150000m },
                    { 34, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Test SIM và sóng sau sửa", 34, 18, 100000m },
                    { 35, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Đánh bóng viền và kính iPhone 15 Pro", 35, 19, 600000m },
                    { 36, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra pin và đo mức tiêu thụ Samsung S24", 36, 20, 500000m }
                });

            migrationBuilder.InsertData(
                table: "OrderHistories",
                columns: new[] { "OrderHistoryId", "CreatedBy", "CusAddress", "CusName", "CusPhone", "DateCreated", "DateModify", "EmployeeId", "ModifyBy", "OrderId", "OrderNote", "ProductColor", "ProductIMEI", "ProductModel", "ProductPassword", "ServiceLevel", "ServiceName", "StatusId", "Technician", "TotalAmount", "WorkplaceId" },
                values: new object[,]
                {
                    { 1, "admin", "12 Kim Mã, Ba Đình, Hà Nội", "Nguyễn Minh Quân", "0909000001", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 1, "Máy bị sập nguồn, không lên màn hình", "Đen", "IMEI0000000001", "iPhone 12 Pro", "1234", "Tiêu chuẩn", "Sửa chữa", 1, "Nguyễn Văn A", 500000m, 1 },
                    { 2, "admin", "45 Dịch Vọng, Cầu Giấy, Hà Nội", "Trần Thị Lan", "0909000002", new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 2, "Pin tụt nhanh, máy nóng bất thường", "Trắng", "IMEI0000000002", "iPhone 13", "5678", "Nhanh", "Sửa chữa", 2, "Nguyễn Văn A", 650000m, 1 },
                    { 3, "admin", "89 Xuân Thủy, Cầu Giấy, Hà Nội", "Lê Hoàng Nam", "0909000003", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", 3, "Màn hình bị sọc xanh, chớp tắt", "Đen", "IMEI0000000003", "Samsung Galaxy S22", "1111", "Hỏa tốc", "Sửa chữa", 3, "Nguyễn Văn A", 1200000m, 1 },
                    { 4, "admin", "102 Trần Duy Hưng, Cầu Giấy, Hà Nội", "Phạm Quốc Huy", "0909000004", new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 4, "Loa ngoài rè, nghe nhỏ", "Xanh", "IMEI0000000004", "iPhone 11", "0000", "Tiêu chuẩn", "Sửa chữa", 4, "Nguyễn Văn A", 400000m, 1 },
                    { 5, "admin", "88 Nguyễn Phong Sắc, Cầu Giấy, Hà Nội", "Vũ Thu Hà", "0909000005", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 5, "Máy treo logo, không vào được hệ điều hành", "Xanh dương", "IMEI0000000005", "Xiaomi 12", "2222", "Nhanh", "Cài đặt", 7, "Nguyễn Văn A", 350000m, 1 },
                    { 6, "admin", "17 Láng Hạ, Đống Đa, Hà Nội", "Đỗ Anh Tuấn", "0909000006", new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 6, "Không sạc được pin", "Đen", "IMEI0000000006", "Oppo A96", "3333", "Tiêu chuẩn", "Sửa chữa", 2, "Nguyễn Văn A", 700000m, 1 },
                    { 7, "admin", "56 Hoàng Quốc Việt, Cầu Giấy, Hà Nội", "Ngô Thị Mai", "0909000007", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", 7, "Máy nóng bất thường khi sử dụng", "Trắng", "IMEI0000000007", "Samsung A73", "4444", "Tiêu chuẩn", "Vệ sinh", 4, "Nguyễn Văn A", 250000m, 1 },
                    { 8, "admin", "21 Nguyễn Văn Huyên, Cầu Giấy, Hà Nội", "Bùi Văn Long", "0909000008", new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 8, "Màn hình hiển thị sai màu", "Đỏ", "IMEI0000000008", "iPhone XR", "5555", "Hỏa tốc", "Sửa chữa", 5, "Nguyễn Văn A", 800000m, 1 },
                    { 9, "admin", "99 Trung Kính, Cầu Giấy, Hà Nội", "Hoàng Thị Vân", "0909000009", new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 9, "Camera sau bị mờ, rung khi chụp", "Xanh", "IMEI0000000009", "Samsung Galaxy A52", "6666", "Nhanh", "Sửa chữa", 6, "Nguyễn Văn A", 450000m, 1 },
                    { 10, "admin", "11 Nguyễn Khánh Toàn, Cầu Giấy, Hà Nội", "Trịnh Đức Mạnh", "0909000010", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 10, "Vỡ kính lưng do rơi", "Tím", "IMEI0000000010", "iPhone 14", "7777", "Hỏa tốc", "Sửa chữa", 7, "Nguyễn Văn A", 1500000m, 1 },
                    { 11, "admin", "5 Phạm Hùng, Nam Từ Liêm, Hà Nội", "Lưu Quốc Thái", "0909000011", new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", 11, "Face ID không hoạt động", "Vàng", "IMEI0000000011", "iPhone XS", "8888", "Nhanh", "Sửa chữa", 4, "Nguyễn Văn A", 900000m, 1 },
                    { 12, "admin", "28 Nguyễn Hoàng, Mỹ Đình, Hà Nội", "Phan Thị Hồng", "0909000012", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 12, "Bản lề gập phát tiếng kêu", "Tím", "IMEI0000000012", "Samsung Z Flip", "9999", "Hỏa tốc", "Sửa chữa", 2, "Nguyễn Văn A", 1100000m, 1 },
                    { 13, "admin", "67 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", "Nguyễn Văn Phúc", "0909000013", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 13, "Cảm ứng lúc được lúc không", "Đen", "IMEI0000000013", "Realme C55", "1010", "Tiêu chuẩn", "Vệ sinh", 1, "Nguyễn Văn A", 300000m, 1 },
                    { 14, "admin", "39 Hoàng Hoa Thám, Ba Đình, Hà Nội", "Đặng Thị Thúy", "0909000014", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", 14, "Pin chai, tắt nguồn đột ngột", "Vàng hồng", "IMEI0000000014", "iPhone 8 Plus", "2020", "Nhanh", "Sửa chữa", 4, "Nguyễn Văn A", 550000m, 1 },
                    { 15, "admin", "74 Trần Bình, Mỹ Đình, Hà Nội", "Mai Quốc Đạt", "0909000015", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 15, "Máy sạc chập chờn, nóng khu vực chân sạc", "Xanh lá", "IMEI0000000015", "Oppo Reno 8", "3030", "Hỏa tốc", "Sửa chữa", 2, "Nguyễn Văn A", 750000m, 1 },
                    { 16, "admin", "9 Trần Quốc Hoàn, Cầu Giấy, Hà Nội", "Ngô Văn Khánh", "0909000016", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 16, "Nút Home bị liệt", "Trắng", "IMEI0000000016", "iPhone SE 2022", "4040", "Tiêu chuẩn", "Sửa chữa", 4, "Nguyễn Văn A", 480000m, 1 },
                    { 17, "admin", "101 Nguyễn Trãi, Thanh Xuân, Hà Nội", "Phạm Thế Anh", "0909000017", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 17, "S-Pen không nhận, lag khi viết", "Đồng", "IMEI0000000017", "Samsung Note 20", "5050", "Nhanh", "Sửa chữa", 3, "Nguyễn Văn A", 850000m, 1 },
                    { 18, "admin", "15 Lê Đức Thọ, Nam Từ Liêm, Hà Nội", "Võ Thị Yến", "0909000018", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", 18, "Máy mất sóng, không nhận SIM", "Xanh dương", "IMEI0000000018", "Xiaomi Redmi Note 12", "6060", "Hỏa tốc", "Sửa chữa", 2, "Nguyễn Văn A", 900000m, 1 },
                    { 19, "admin", "66 Võ Chí Công, Tây Hồ, Hà Nội", "Đinh Văn Toàn", "0909000019", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 19, "Khung viền trầy xước nhiều", "Titan xám", "IMEI0000000019", "iPhone 15 Pro", "7070", "Tiêu chuẩn", "Vệ sinh", 7, "Nguyễn Văn A", 600000m, 1 },
                    { 20, "admin", "120 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", "Lương Thị Hạnh", "0909000020", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", 20, "Pin tụt nhanh dù không sử dụng", "Đen", "IMEI0000000020", "Samsung Galaxy S24", "8080", "Nhanh", "Kiểm tra", 1, "Nguyễn Văn A", 500000m, 1 }
                });

            migrationBuilder.InsertData(
                table: "ServiceLevels",
                columns: new[] { "ServiceLevelId", "Description", "ExtraPrice", "LevelName" },
                values: new object[,]
                {
                    { 1, "Thời gian sửa bình thường", 0m, "Tiêu chuẩn" },
                    { 2, "Ưu tiên sửa nhanh", 50000m, "Nhanh" },
                    { 3, "Sửa ngay lập tức", 100000m, "Hỏa tốc" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "ServiceId", "Description", "ServiceName" },
                values: new object[,]
                {
                    { 1, "Bảo hành các lỗi liên quan đến phần mềm, lỗi nhà phát hành", "Bảo hành" },
                    { 2, "Sửa chữa lỗi xảy ra do người dùng", "Sửa chữa" },
                    { 3, "Cài đặt phần mềm", "Cài đặt" },
                    { 4, "Vệ sinh, làm sạch máy", "Vệ sinh" }
                });

            migrationBuilder.InsertData(
                table: "Statuses",
                columns: new[] { "StatusId", "Description", "StatusName" },
                values: new object[,]
                {
                    { 1, "Máy vừa được tiếp nhận", "Tiếp nhận" },
                    { 2, "Kỹ thuật viên đang sửa chữa", "Đang sửa" },
                    { 3, "Đang chờ linh kiện thay thế", "Chờ linh kiện" },
                    { 4, "Sửa xong, chờ trả khách", "Hoàn thành" },
                    { 5, "Máy lỗi nặng, không thể sửa", "Không sửa được" },
                    { 6, "Khách hủy dịch vụ sửa chữa", "Khách hủy đơn" },
                    { 7, "Khách đã nhận máy", "Đã trả máy" }
                });

            migrationBuilder.InsertData(
                table: "Workplaces",
                columns: new[] { "WorkplaceId", "Address", "Code", "CreatedAt", "HomePhone", "Hotline", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "314 Phố Vọng", "PV", new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7657), "0281111111", "0909000001", "Chi nhánh Phố Vọng", null },
                    { 2, "154 Nguyễn Xiển", "NX", new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7668), "0282222222", "0909000002", "Chi nhánh Nguyễn Xiển", null },
                    { 3, "33 Hào Nam", "HN", new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7670), "0283333333", "0909000003", "Chi nhánh Hào Nam", null }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "CreatedAt", "Email", "FullName", "Password", "Phone", "Role", "UpdatedAt", "Username", "WorkplaceId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7797), "admin@phonecare.com", "Admin System", "123456", "0909123456", "Admin", null, "admin", 1 },
                    { 2, new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7800), "staff01@phonecare.com", "Nguyễn Văn A", "123456", "0909234567", "Technician", null, "staff01", 1 },
                    { 3, new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7803), "staff02@phonecare.com", "Phạm Trung B", "123456", "0909345678", "Technician", null, "staff02", 1 },
                    { 4, new DateTime(2026, 2, 3, 11, 5, 53, 568, DateTimeKind.Local).AddTicks(7805), "staff03@phonecare.com", "Trần Thị C", "123456", "0909456789", "Cashier", null, "staff03", 1 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CreatedBy", "CusAddress", "CusName", "CusPhone", "DateCreated", "DateModify", "EmployeeId", "ModifyBy", "OrderNote", "ProductColor", "ProductIMEI", "ProductModel", "ProductPassword", "ServiceLevel", "ServiceName", "StatusId", "Technician", "TotalAmount", "WorkplaceId" },
                values: new object[,]
                {
                    { 1, "admin", "12 Kim Mã, Ba Đình, Hà Nội", "Nguyễn Minh Quân", "0909000001", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Máy sập nguồn đột ngột, không thể khởi động lại", "Đen", "IMEI0000000001", "iPhone 12 Pro", "1234", "Tiêu chuẩn", "Sửa chữa", 1, "Nguyễn Văn A", 500000m, 1 },
                    { 2, "admin", "45 Dịch Vọng, Cầu Giấy, Hà Nội", "Trần Thị Lan", "0909000002", new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Pin tụt rất nhanh dù không sử dụng nhiều", "Trắng", "IMEI0000000002", "iPhone 13", "5678", "Nhanh", "Sửa chữa", 2, "Nguyễn Văn A", 650000m, 1 },
                    { 3, "admin", "89 Xuân Thủy, Cầu Giấy, Hà Nội", "Lê Hoàng Nam", "0909000003", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", "Màn hình xuất hiện sọc xanh và chớp tắt liên tục", "Đen", "IMEI0000000003", "Samsung Galaxy S22", "1111", "Hỏa tốc", "Sửa chữa", 3, "Nguyễn Văn A", 1200000m, 1 },
                    { 4, "admin", "102 Nguyễn Trãi, Thanh Xuân, Hà Nội", "Phạm Thu Hằng", "0909000004", new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Loa ngoài bị rè, âm thanh nhỏ và méo tiếng", "Đỏ", "IMEI0000000004", "iPhone 11", "2222", "Tiêu chuẩn", "Sửa chữa", 4, "Nguyễn Văn A", 400000m, 2 },
                    { 5, "admin", "18 Trần Thái Tông, Cầu Giấy, Hà Nội", "Vũ Đức Long", "0909000005", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Máy treo logo khi khởi động, không vào được hệ điều hành", "Xanh", "IMEI0000000005", "Xiaomi 12", "3333", "Nhanh", "Cài đặt", 5, "Nguyễn Văn A", 350000m, 2 },
                    { 6, "admin", "55 Lạc Long Quân, Tây Hồ, Hà Nội", "Đỗ Thị Mai", "0909000006", new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", "Cắm sạc không vào pin, cổng sạc bị lỏng", "Đen", "IMEI0000000006", "Oppo A96", "4444", "Hỏa tốc", "Sửa chữa", 6, "Nguyễn Văn A", 700000m, 1 },
                    { 7, "admin", "9 Hoàng Quốc Việt, Cầu Giấy, Hà Nội", "Hoàng Văn Tùng", "0909000007", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Máy chạy chậm, giật lag nhiều khi sử dụng", "Trắng", "IMEI0000000007", "Vivo Y20", "5555", "Tiêu chuẩn", "Vệ sinh", 7, "Nguyễn Văn A", 250000m, 1 },
                    { 8, "admin", "67 Nguyễn Phong Sắc, Cầu Giấy, Hà Nội", "Nguyễn Thị Hồng", "0909000008", new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Màn hình ám vàng, hiển thị màu sắc không chuẩn", "Vàng", "IMEI0000000008", "iPhone XR", "6666", "Nhanh", "Sửa chữa", 1, "Nguyễn Văn A", 800000m, 2 },
                    { 9, "admin", "21 Trung Kính, Cầu Giấy, Hà Nội", "Trịnh Quốc Bảo", "0909000009", new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", "Camera sau bị mờ, không lấy nét được", "Đen", "IMEI0000000009", "Samsung Galaxy A52", "7777", "Tiêu chuẩn", "Sửa chữa", 2, "Nguyễn Văn A", 450000m, 1 },
                    { 10, "admin", "88 Láng Hạ, Đống Đa, Hà Nội", "Lương Thu Hà", "0909000010", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Vỡ kính lưng do rơi từ trên cao", "Tím", "IMEI0000000010", "iPhone 14", "8888", "Hỏa tốc", "Sửa chữa", 3, "Nguyễn Văn A", 1500000m, 2 },
                    { 11, "admin", "14 Nguyễn Chí Thanh, Đống Đa, Hà Nội", "Phan Tuấn Anh", "0909000011", new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Face ID không hoạt động sau khi rơi nước", "Xám", "IMEI0000000011", "iPhone XS", "9999", "Tiêu chuẩn", "Sửa chữa", 4, "Nguyễn Văn A", 900000m, 1 },
                    { 12, "admin", "33 Lê Văn Lương, Thanh Xuân, Hà Nội", "Ngô Thị Hạnh", "0909000012", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", "Bản lề phát ra tiếng kêu khi gập mở máy", "Tím", "IMEI0000000012", "Samsung Galaxy Z Flip", "1212", "Nhanh", "Sửa chữa", 5, "Nguyễn Văn A", 1100000m, 2 },
                    { 13, "admin", "90 Trường Chinh, Thanh Xuân, Hà Nội", "Đặng Văn Sơn", "0909000013", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Máy bị đơ cảm ứng khi chơi game", "Vàng", "IMEI0000000013", "Realme C55", "1313", "Tiêu chuẩn", "Vệ sinh", 6, "Nguyễn Văn A", 300000m, 1 },
                    { 14, "admin", "5 Lý Thường Kiệt, Hoàn Kiếm, Hà Nội", "Bùi Ngọc Linh", "0909000014", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Pin chai nặng, phần trăm pin nhảy liên tục", "Vàng", "IMEI0000000014", "iPhone 8 Plus", "1414", "Nhanh", "Sửa chữa", 7, "Nguyễn Văn A", 550000m, 2 },
                    { 15, "admin", "61 Nguyễn Xiển, Thanh Xuân, Hà Nội", "Mai Quốc Khánh", "0909000015", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", "Máy bị nóng bất thường khi sạc pin", "Xanh", "IMEI0000000015", "Oppo Reno 8", "1515", "Hỏa tốc", "Sửa chữa", 1, "Nguyễn Văn A", 750000m, 1 },
                    { 16, "admin", "120 Hồ Tùng Mậu, Bắc Từ Liêm, Hà Nội", "Nguyễn Thị Thu", "0909000016", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Nút home bấm không ăn", "Đen", "IMEI0000000016", "iPhone SE 2022", "1616", "Tiêu chuẩn", "Sửa chữa", 2, "Nguyễn Văn A", 480000m, 2 },
                    { 17, "admin", "7 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", "Tạ Văn Phúc", "0909000017", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Bút S-Pen không nhận thao tác", "Đồng", "IMEI0000000017", "Samsung Galaxy Note 20", "1717", "Nhanh", "Sửa chữa", 3, "Nguyễn Văn A", 850000m, 1 },
                    { 18, "admin", "42 Minh Khai, Hai Bà Trưng, Hà Nội", "Lê Thị Phương", "0909000018", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "admin", "Máy bị mất sóng, không nhận SIM", "Xanh", "IMEI0000000018", "Xiaomi Redmi Note 12", "1818", "Hỏa tốc", "Sửa chữa", 4, "Nguyễn Văn A", 900000m, 2 },
                    { 19, "admin", "15 Đại Cồ Việt, Hai Bà Trưng, Hà Nội", "Nguyễn Văn Dũng", "0909000019", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Máy bị trầy viền và xước kính màn hình", "Titan", "IMEI0000000019", "iPhone 15 Pro", "1919", "Tiêu chuẩn", "Bảo dưỡng", 5, "Nguyễn Văn A", 600000m, 1 },
                    { 20, "admin", "73 Nguyễn Văn Cừ, Long Biên, Hà Nội", "Phạm Hải Yến", "0909000020", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "admin", "Máy mới mua nhưng pin hao nhanh bất thường", "Bạc", "IMEI0000000020", "Samsung Galaxy S24", "2020", "Nhanh", "Kiểm tra", 6, "Nguyễn Văn A", 500000m, 2 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "CreatedBy", "DateCreated", "DateModify", "ModifyBy", "Name", "OrderId", "Price" },
                values: new object[,]
                {
                    { 1, "admin", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin iPhone 12 Pro chính hãng", 1, 350000m },
                    { 2, "admin", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh mainboard và kiểm tra nguồn", 1, 150000m },
                    { 3, "admin", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Công tháo lắp và test tổng thể", 1, 0m },
                    { 4, "admin", new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin iPhone 13 dung lượng cao", 2, 650000m },
                    { 5, "admin", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình Samsung Galaxy S22 AMOLED", 3, 950000m },
                    { 6, "admin", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Dán cường lực chống trầy", 3, 150000m },
                    { 7, "admin", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra và hiệu chỉnh màu màn hình", 3, 100000m },
                    { 8, "admin", new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay loa ngoài iPhone 11", 4, 400000m },
                    { 9, "admin", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Cài lại ROM gốc Xiaomi 12", 5, 200000m },
                    { 10, "admin", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sao lưu dữ liệu khách hàng", 5, 100000m },
                    { 11, "admin", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra lỗi phần cứng sau cài đặt", 5, 50000m },
                    { 12, "admin", new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay chân sạc Oppo A96", 6, 700000m },
                    { 13, "admin", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh bụi bẩn bên trong máy", 7, 150000m },
                    { 14, "admin", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Tra keo tản nhiệt mới cho CPU", 7, 50000m },
                    { 15, "admin", new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Reset máy và tối ưu hệ thống", 7, 50000m },
                    { 16, "admin", new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Hiệu chỉnh màu màn hình iPhone XR", 8, 800000m },
                    { 17, "admin", new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay camera sau Samsung Galaxy A52", 9, 450000m },
                    { 18, "admin", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay kính lưng iPhone 14", 10, 1100000m },
                    { 19, "admin", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh khung viền và camera", 10, 200000m },
                    { 20, "admin", new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Test chống bụi và hoàn thiện", 10, 200000m },
                    { 21, "admin", new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa Face ID iPhone XS", 11, 900000m },
                    { 22, "admin", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay bản lề Samsung Z Flip", 12, 800000m },
                    { 23, "admin", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Bôi trơn bản lề và căn chỉnh", 12, 200000m },
                    { 24, "admin", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra độ bền sau sửa chữa", 12, 100000m },
                    { 25, "admin", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh và kiểm tra cảm ứng Realme C55", 13, 300000m },
                    { 26, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin iPhone 8 Plus", 14, 550000m },
                    { 27, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra IC sạc Oppo Reno 8", 15, 300000m },
                    { 28, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh và thay keo tản nhiệt", 15, 200000m },
                    { 29, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Test nhiệt độ và dòng sạc", 15, 250000m },
                    { 30, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay nút Home iPhone SE 2022", 16, 480000m },
                    { 31, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa S-Pen Samsung Note 20", 17, 850000m },
                    { 32, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa IC sóng Xiaomi Redmi Note 12", 18, 650000m },
                    { 33, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay anten thu sóng", 18, 150000m },
                    { 34, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Test SIM và sóng sau sửa", 18, 100000m },
                    { 35, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Đánh bóng viền và kính iPhone 15 Pro", 19, 600000m },
                    { 36, "admin", new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Kiểm tra pin và đo mức tiêu thụ Samsung S24", 20, 500000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Username",
                table: "Employees",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_WorkplaceId",
                table: "Employees",
                column: "WorkplaceId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetailHistories_OrderDetailId",
                table: "OrderDetailHistories",
                column: "OrderDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderHistories_OrderId",
                table: "OrderHistories",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CusPhone",
                table: "Orders",
                column: "CusPhone");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_EmployeeId",
                table: "Orders",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_StatusId",
                table: "Orders",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_WorkplaceId",
                table: "Orders",
                column: "WorkplaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceName",
                table: "Services",
                column: "ServiceName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workplaces_Code",
                table: "Workplaces",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetailHistories");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "OrderHistories");

            migrationBuilder.DropTable(
                name: "ServiceLevels");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.DropTable(
                name: "Workplaces");
        }
    }
}
