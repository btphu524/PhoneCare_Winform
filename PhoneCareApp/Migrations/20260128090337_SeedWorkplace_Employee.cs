using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PhoneCareApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedWorkplace_Employee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Workplaces",
                columns: new[] { "WorkplaceId", "Address", "Code", "HomePhone", "Hotline", "Name" },
                values: new object[,]
                {
                    { 1, "123 Kim Mã, Ba Đình", "BĐ", "0281111111", "0909000001", "Chi nhánh Ba Đình" },
                    { 2, "456 Dịch Vọng, Cầu Giấy", "CG", "0282222222", "0909000002", "Chi nhánh Cầu Giấy" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "CreatedAt", "Email", "FullName", "Password", "Phone", "Role", "UpdatedAt", "Username", "WorkplaceId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 28, 16, 3, 37, 524, DateTimeKind.Local).AddTicks(7551), "admin@phonecare.com", "Admin System", "123456", "0909123456", "Admin", null, "admin", 1 },
                    { 2, new DateTime(2026, 1, 28, 16, 3, 37, 524, DateTimeKind.Local).AddTicks(7563), "staff01@phonecare.com", "Nguyễn Văn A", "123456", "0909234567", "Technician", null, "staff01", 1 },
                    { 3, new DateTime(2026, 1, 28, 16, 3, 37, 524, DateTimeKind.Local).AddTicks(7565), "staff02@phonecare.com", "Trần Thị B", "123456", "0909345678", "Cashier", null, "staff02", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 1);
        }
    }
}
