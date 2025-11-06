using Microsoft.EntityFrameworkCore;
using QLSPCuaHang.Models;

namespace QLSPCuaHang.Data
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
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
            
            // Seed dữ liệu mẫu 
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Gạo ST25 Túi 5kg",
                    Price = 350000,
                    Stock = 50,
                    Description = "Gạo thơm đặc sản Sóc Trăng, dẻo và ngon cơm"
                },
                new Product
                {
                    Id = 2,
                    Name = "Nước mắm Nam Ngư 900ml",
                    Price = 38000,
                    Stock = 100,
                    Description = "Nước mắm hảo hạng, hương vị truyền thống Việt Nam"
                },
                new Product
                {
                    Id = 3,
                    Name = "Dầu ăn Tường An 1L",
                    Price = 55000,
                    Stock = 80,
                    Description = "Dầu thực vật tinh luyện, tốt cho sức khỏe"
                },
                new Product
                {
                    Id = 4,
                    Name = "Bột giặt Omo Matic 3.8kg",
                    Price = 300000,
                    Stock = 30,
                    Description = "Bột giặt chuyên dụng cho máy giặt, sạch sâu và thơm lâu"
                },
                new Product
                {
                    Id = 5,
                    Name = "Sữa tươi Vinamilk 1L (có đường)",
                    Price = 40000,
                    Stock = 60,
                    Description = "Sữa tươi tiệt trùng bổ sung canxi, vị ngọt dịu"
                },
                new Product
                {
                    Id = 6,
                    Name = "Khăn giấy Pulppy 3 lớp",
                    Price = 26000,
                    Stock = 40,
                    Description = "Khăn giấy mềm mịn, an toàn cho da"
                },
                new Product
                {
                    Id = 7,
                    Name = "Nước suối Lavie 500ml",
                    Price = 6000,
                    Stock = 200,
                    Description = "Nước khoáng thiên nhiên đóng chai, tinh khiết"
                },
                new Product
                {
                    Id = 8,
                    Name = "Trứng gà tươi 10 quả",
                    Price = 42000,
                    Stock = 25,
                    Description = "Trứng gà tươi loại 1, nguồn cung an toàn"
                },
                new Product
                {
                    Id = 9,
                    Name = "Đường trắng Biên Hòa 1kg",
                    Price = 28000,
                    Stock = 70,
                    Description = "Đường tinh luyện trắng mịn, vị ngọt thanh"
                },
                new Product
                {
                    Id = 10,
                    Name = "Nước rửa chén Sunlight Chanh 750ml",
                    Price = 39000,
                    Stock = 45,
                    Description = "Nước rửa chén hương chanh, sạch nhờ công nghệ diệt dầu"
                }
            );
        }   
    }
}