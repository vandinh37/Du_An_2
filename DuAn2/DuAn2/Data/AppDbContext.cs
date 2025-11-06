using DuAn2.Models;
using Microsoft.EntityFrameworkCore;

namespace DuAn2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình kiểu decimal
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // Seed dữ liệu cố định
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Chuột Logitech G102", Description = "Chuột gaming LED RGB", Price = 399000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 2, Name = "Bàn phím DareU EK87", Description = "Bàn phím cơ Blue Switch", Price = 599000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 3, Name = "Tai nghe Sony WH-CH510", Description = "Tai nghe Bluetooth nhẹ", Price = 890000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 4, Name = "Loa Bluetooth JBL Go 3", Description = "Âm thanh mạnh mẽ", Price = 1090000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 5, Name = "Ổ cứng SSD Kingston 240GB", Description = "Tốc độ cao giá tốt", Price = 650000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 6, Name = "USB 32GB Sandisk", Description = "Gọn nhẹ, tiện dụng", Price = 150000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 7, Name = "Quạt tản nhiệt Coolmoon", Description = "LED RGB siêu đẹp", Price = 129000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 8, Name = "Laptop Stand Nhôm", Description = "Giúp ngồi đúng tư thế", Price = 189000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 9, Name = "Sạc dự phòng Xiaomi 10000mAh", Description = "Sạc nhanh 18W", Price = 490000, CreatedAt = new DateTime(2024, 01, 01) },
                new Product { Id = 10, Name = "Dây cáp Type-C Anker", Description = "Bền - Nhanh", Price = 220000, CreatedAt = new DateTime(2024, 01, 01) }
            );
        }
    }
}
