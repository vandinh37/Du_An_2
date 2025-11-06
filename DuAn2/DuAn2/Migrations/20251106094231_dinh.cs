using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DuAn2.Migrations
{
    /// <inheritdoc />
    public partial class dinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuột gaming LED RGB", "Chuột Logitech G102", 399000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn phím cơ Blue Switch", "Bàn phím DareU EK87", 599000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tai nghe Bluetooth nhẹ", "Tai nghe Sony WH-CH510", 890000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Âm thanh mạnh mẽ", "Loa Bluetooth JBL Go 3", 1090000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tốc độ cao giá tốt", "Ổ cứng SSD Kingston 240GB", 650000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gọn nhẹ, tiện dụng", "USB 32GB Sandisk", 150000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LED RGB siêu đẹp", "Quạt tản nhiệt Coolmoon", 129000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Giúp ngồi đúng tư thế", "Laptop Stand Nhôm", 189000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sạc nhanh 18W", "Sạc dự phòng Xiaomi 10000mAh", 490000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bền - Nhanh", "Dây cáp Type-C Anker", 220000m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 186, DateTimeKind.Local).AddTicks(605), "Thức uống hot, vị ngọt dịu, trân châu mềm dai.", "Trà Sữa Trân Châu Đường Đen", 35000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2780), "Đậm vị cà phê Việt, thơm béo hài hòa.", "Cà Phê Sữa Đá", 25000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2791), "Thịt nướng ướp đậm đà, rau tươi, nước sốt đặc trưng.", "Bánh Mì Thịt Nướng", 20000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2792), "Pizza phô mai kéo sợi thơm lừng.", "Pizza Phô Mai", 89000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2793), "Thịt bò nướng, phô mai tan chảy, ăn siêu cuốn.", "Burger Bò Phô Mai", 72000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2795), "Vỏ giòn rụm, thịt mềm mọng nước.", "Gà Rán Giòn Cay", 45000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2796), "Giòn lâu, tẩm gia vị hấp dẫn.", "Khoai Tây Chiên", 30000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2797), "Đậm đà sốt Nhật, thơm ngon.", "Cơm Gà Sốt Teriyaki", 55000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2798), "Giải nhiệt, thanh mát.", "Hồng Trà Chanh", 28000m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "Description", "Name", "Price" },
                values: new object[] { new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2799), "Matcha Nhật Bản vị thanh, sữa béo nhẹ.", "Matcha Latte", 42000m });
        }
    }
}
