using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PhoneCareApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedStatusService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 9, 58, 17, 355, DateTimeKind.Local).AddTicks(2206));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 9, 58, 17, 355, DateTimeKind.Local).AddTicks(2209));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 9, 58, 17, 355, DateTimeKind.Local).AddTicks(2211));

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
                    { 1, "Thay màn hình điện thoại", "Thay màn hình" },
                    { 2, "Thay pin điện thoại", "Thay pin" },
                    { 3, "Sửa chữa mainboard", "Sửa main" },
                    { 4, "Vệ sinh, làm sạch máy", "Vệ sinh máy" }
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

            migrationBuilder.UpdateData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 9, 58, 17, 355, DateTimeKind.Local).AddTicks(2082));

            migrationBuilder.UpdateData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 9, 58, 17, 355, DateTimeKind.Local).AddTicks(2094));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ServiceLevels",
                keyColumn: "ServiceLevelId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ServiceLevels",
                keyColumn: "ServiceLevelId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceLevels",
                keyColumn: "ServiceLevelId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "ServiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "ServiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "ServiceId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "ServiceId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Statuses",
                keyColumn: "StatusId",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 29, 16, 7, 15, 32, DateTimeKind.Local).AddTicks(9906));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 29, 16, 7, 15, 32, DateTimeKind.Local).AddTicks(9917));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 29, 16, 7, 15, 32, DateTimeKind.Local).AddTicks(9920));

            migrationBuilder.UpdateData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
