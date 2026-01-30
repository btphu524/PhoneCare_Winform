using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PhoneCareApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedOrderOrderDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 10, 22, 16, 55, DateTimeKind.Local).AddTicks(1431));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 10, 22, 16, 55, DateTimeKind.Local).AddTicks(1434));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 10, 22, 16, 55, DateTimeKind.Local).AddTicks(1436));

            migrationBuilder.InsertData(
                table: "OrderDetailHistories",
                columns: new[] { "OrderDetailHistoryId", "CreatedBy", "DateCreated", "DateModify", "ModifyBy", "Name", "OrderDetailId", "OrderId", "Price", "ServiceId" },
                values: new object[,]
                {
                    { 1, "admin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình", 1, 1, 1400000m, 1 },
                    { 2, "admin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 2, 1, 100000m, 4 },
                    { 3, "admin", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin", 3, 2, 800000m, 2 },
                    { 4, "admin", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa main", 4, 3, 1600000m, 3 },
                    { 5, "admin", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin", 5, 3, 300000m, 2 },
                    { 6, "admin", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 6, 3, 100000m, 4 },
                    { 7, "admin", new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay loa", 7, 4, 600000m, 2 },
                    { 8, "admin", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay kính lưng", 8, 5, 700000m, 1 },
                    { 9, "admin", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin", 9, 6, 500000m, 2 },
                    { 10, "admin", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa sóng", 10, 7, 700000m, 3 },
                    { 11, "admin", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 11, 7, 100000m, 4 },
                    { 12, "admin", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa chân sạc", 12, 8, 400000m, 2 },
                    { 13, "admin", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa FaceID", 13, 9, 1200000m, 3 },
                    { 14, "admin", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình", 14, 10, 650000m, 1 },
                    { 15, "admin", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình", 15, 11, 2100000m, 1 },
                    { 16, "admin", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 16, 11, 100000m, 4 },
                    { 17, "admin", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Xử lý nhiệt", 17, 12, 1000000m, 3 },
                    { 18, "admin", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa SIM", 18, 13, 750000m, 3 },
                    { 19, "admin", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay mic", 19, 14, 550000m, 2 },
                    { 20, "admin", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Xử lý nước", 20, 15, 1300000m, 3 }
                });

            migrationBuilder.InsertData(
                table: "OrderHistories",
                columns: new[] { "OrderHistoryId", "CreatedBy", "CusAddress", "CusName", "CusPhone", "DateCreated", "DateModify", "EmployeeId", "ModifyBy", "OrderId", "OrderNote", "ProductColor", "ProductIMEI", "ProductModel", "ProductPassword", "ServiceLevelId", "StatusId", "TotalAmount", "WorkplaceId" },
                values: new object[,]
                {
                    { 1, "admin", "Q1 HCM", "Nguyễn Văn A", "0900000001", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 1, "Vỡ màn hình", "Đen", "IMEI001", "iPhone 13", "1111", 2, 1, 1500000m, 1 },
                    { 2, "admin", "Q3 HCM", "Trần Văn B", "0900000002", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 2, "Pin yếu", "Trắng", "IMEI002", "Samsung S21", "2222", 1, 1, 800000m, 1 },
                    { 3, "admin", "Q5 HCM", "Lê Văn C", "0900000003", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 3, "Không lên nguồn", "Xanh", "IMEI003", "iPhone 12", "3333", 3, 2, 2000000m, 1 },
                    { 4, "admin", "Q7 HCM", "Phạm Thị D", "0900000004", new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 4, "Loa rè", "Đen", "IMEI004", "Xiaomi Mi 11", "4444", 1, 3, 600000m, 1 },
                    { 5, "admin", "Q10 HCM", "Ngô Văn E", "0900000005", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 5, "Vỡ kính lưng", "Bạc", "IMEI005", "Oppo Reno 6", "5555", 2, 1, 700000m, 1 },
                    { 6, "admin", "Q8 HCM", "Đặng Văn F", "0900000006", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 6, "Thay pin", "Xám", "IMEI006", "iPhone X", "6666", 1, 2, 500000m, 1 },
                    { 7, "admin", "Q4 HCM", "Võ Thị G", "0900000007", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 7, "Mất sóng", "Xanh", "IMEI007", "Samsung A52", "7777", 2, 3, 800000m, 1 },
                    { 8, "admin", "Q6 HCM", "Huỳnh Văn H", "0900000008", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 8, "Sạc không vào", "Đen", "IMEI008", "Realme 8", "8888", 1, 1, 400000m, 1 },
                    { 9, "admin", "Q11 HCM", "Phan Văn I", "0900000009", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 9, "FaceID lỗi", "Trắng", "IMEI009", "iPhone 11", "9999", 3, 2, 1200000m, 1 },
                    { 10, "admin", "Q12 HCM", "Mai Thị K", "0900000010", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 10, "Loạn cảm ứng", "Xanh", "IMEI010", "Vivo Y20", "1010", 2, 3, 650000m, 1 },
                    { 11, "admin", "Tân Bình", "Bùi Văn L", "0900000011", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 11, "Vỡ màn hình", "Tím", "IMEI011", "iPhone 14", "1110", 3, 1, 2200000m, 1 },
                    { 12, "admin", "Bình Thạnh", "Đỗ Thị M", "0900000012", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 12, "Máy nóng", "Kem", "IMEI012", "Samsung S23", "1212", 2, 2, 1000000m, 1 },
                    { 13, "admin", "Gò Vấp", "Tạ Văn N", "0900000013", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 13, "Không nhận SIM", "Xanh", "IMEI013", "Nokia 8.3", "1313", 1, 3, 750000m, 1 },
                    { 14, "admin", "Thủ Đức", "Hồ Văn O", "0900000014", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 14, "Mất mic", "Đỏ", "IMEI014", "iPhone XR", "1414", 1, 1, 550000m, 1 },
                    { 15, "admin", "Q9 HCM", "Lý Thị P", "0900000015", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", 15, "Vào nước", "Đen", "IMEI015", "Oppo A95", "1515", 3, 2, 1300000m, 1 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CreatedBy", "CusAddress", "CusName", "CusPhone", "DateCreated", "DateModify", "EmployeeId", "ModifyBy", "OrderNote", "ProductColor", "ProductIMEI", "ProductModel", "ProductPassword", "ServiceLevelId", "StatusId", "TotalAmount", "WorkplaceId" },
                values: new object[,]
                {
                    { 1, "admin", "Q1 HCM", "Nguyễn Văn A", "0900000001", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Vỡ màn hình", "Đen", "IMEI001", "iPhone 13", "1111", 2, 1, 1500000m, 1 },
                    { 2, "admin", "Q3 HCM", "Trần Văn B", "0900000002", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Pin yếu", "Trắng", "IMEI002", "Samsung S21", "2222", 1, 1, 800000m, 1 },
                    { 3, "admin", "Q5 HCM", "Lê Văn C", "0900000003", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Không lên nguồn", "Xanh", "IMEI003", "iPhone 12", "3333", 3, 2, 2000000m, 1 },
                    { 4, "admin", "Q7 HCM", "Phạm Thị D", "0900000004", new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Loa rè", "Đen", "IMEI004", "Xiaomi Mi 11", "4444", 1, 3, 600000m, 1 },
                    { 5, "admin", "Q10 HCM", "Ngô Văn E", "0900000005", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Vỡ kính lưng", "Bạc", "IMEI005", "Oppo Reno 6", "5555", 2, 1, 700000m, 1 },
                    { 6, "admin", "Q8 HCM", "Đặng Văn F", "0900000006", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Thay pin", "Xám", "IMEI006", "iPhone X", "6666", 1, 2, 500000m, 1 },
                    { 7, "admin", "Q4 HCM", "Võ Thị G", "0900000007", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Mất sóng", "Xanh", "IMEI007", "Samsung A52", "7777", 2, 3, 800000m, 1 },
                    { 8, "admin", "Q6 HCM", "Huỳnh Văn H", "0900000008", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Sạc không vào", "Đen", "IMEI008", "Realme 8", "8888", 1, 1, 400000m, 1 },
                    { 9, "admin", "Q11 HCM", "Phan Văn I", "0900000009", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "FaceID lỗi", "Trắng", "IMEI009", "iPhone 11", "9999", 3, 2, 1200000m, 1 },
                    { 10, "admin", "Q12 HCM", "Mai Thị K", "0900000010", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Loạn cảm ứng", "Xanh", "IMEI010", "Vivo Y20", "1010", 2, 3, 650000m, 1 },
                    { 11, "admin", "Tân Bình", "Bùi Văn L", "0900000011", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Vỡ màn hình", "Tím", "IMEI011", "iPhone 14", "1110", 3, 1, 2200000m, 1 },
                    { 12, "admin", "Bình Thạnh", "Đỗ Thị M", "0900000012", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Máy nóng", "Kem", "IMEI012", "Samsung S23", "1212", 2, 2, 1000000m, 1 },
                    { 13, "admin", "Gò Vấp", "Tạ Văn N", "0900000013", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Không nhận SIM", "Xanh", "IMEI013", "Nokia 8.3", "1313", 1, 3, 750000m, 1 },
                    { 14, "admin", "Thủ Đức", "Hồ Văn O", "0900000014", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Mất mic", "Đỏ", "IMEI014", "iPhone XR", "1414", 1, 1, 550000m, 1 },
                    { 15, "admin", "Q9 HCM", "Lý Thị P", "0900000015", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "admin", "Vào nước", "Đen", "IMEI015", "Oppo A95", "1515", 3, 2, 1300000m, 1 }
                });

            migrationBuilder.UpdateData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 10, 22, 16, 55, DateTimeKind.Local).AddTicks(1316));

            migrationBuilder.UpdateData(
                table: "Workplaces",
                keyColumn: "WorkplaceId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 30, 10, 22, 16, 55, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "CreatedBy", "DateCreated", "DateModify", "ModifyBy", "Name", "OrderId", "Price", "ServiceId" },
                values: new object[,]
                {
                    { 1, "admin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình", 1, 1400000m, 1 },
                    { 2, "admin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 1, 100000m, 4 },
                    { 3, "admin", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin", 2, 800000m, 2 },
                    { 4, "admin", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa main", 3, 1600000m, 3 },
                    { 5, "admin", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin", 3, 300000m, 2 },
                    { 6, "admin", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 3, 100000m, 4 },
                    { 7, "admin", new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay loa", 4, 600000m, 2 },
                    { 8, "admin", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay kính lưng", 5, 700000m, 1 },
                    { 9, "admin", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay pin", 6, 500000m, 2 },
                    { 10, "admin", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa sóng", 7, 700000m, 3 },
                    { 11, "admin", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 7, 100000m, 4 },
                    { 12, "admin", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa chân sạc", 8, 400000m, 2 },
                    { 13, "admin", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa FaceID", 9, 1200000m, 3 },
                    { 14, "admin", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình", 10, 650000m, 1 },
                    { 15, "admin", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay màn hình", 11, 2100000m, 1 },
                    { 16, "admin", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Vệ sinh máy", 11, 100000m, 4 },
                    { 17, "admin", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Xử lý nhiệt", 12, 1000000m, 3 },
                    { 18, "admin", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Sửa SIM", 13, 750000m, 3 },
                    { 19, "admin", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Thay mic", 14, 550000m, 2 },
                    { 20, "admin", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "Xử lý nước", 15, 1300000m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderDetailHistories",
                keyColumn: "OrderDetailHistoryId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderHistories",
                keyColumn: "OrderHistoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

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
    }
}
