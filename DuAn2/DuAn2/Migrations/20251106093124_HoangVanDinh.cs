using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DuAn2.Migrations
{
    /// <inheritdoc />
    public partial class HoangVanDinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 6, 16, 31, 24, 186, DateTimeKind.Local).AddTicks(605), "Thức uống hot, vị ngọt dịu, trân châu mềm dai.", "Trà Sữa Trân Châu Đường Đen", 35000m },
                    { 2, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2780), "Đậm vị cà phê Việt, thơm béo hài hòa.", "Cà Phê Sữa Đá", 25000m },
                    { 3, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2791), "Thịt nướng ướp đậm đà, rau tươi, nước sốt đặc trưng.", "Bánh Mì Thịt Nướng", 20000m },
                    { 4, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2792), "Pizza phô mai kéo sợi thơm lừng.", "Pizza Phô Mai", 89000m },
                    { 5, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2793), "Thịt bò nướng, phô mai tan chảy, ăn siêu cuốn.", "Burger Bò Phô Mai", 72000m },
                    { 6, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2795), "Vỏ giòn rụm, thịt mềm mọng nước.", "Gà Rán Giòn Cay", 45000m },
                    { 7, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2796), "Giòn lâu, tẩm gia vị hấp dẫn.", "Khoai Tây Chiên", 30000m },
                    { 8, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2797), "Đậm đà sốt Nhật, thơm ngon.", "Cơm Gà Sốt Teriyaki", 55000m },
                    { 9, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2798), "Giải nhiệt, thanh mát.", "Hồng Trà Chanh", 28000m },
                    { 10, new DateTime(2025, 11, 6, 16, 31, 24, 189, DateTimeKind.Local).AddTicks(2799), "Matcha Nhật Bản vị thanh, sữa béo nhẹ.", "Matcha Latte", 42000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
