using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;

namespace BT_WinForm__ADO.NET
{
    public class MyDbContext : DbContext
    {
        // Khai báo bảng Products
        public DbSet<ProductDTO> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Thay chuỗi kết nối của bạn vào đây
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-74S139L;Initial Catalog=QuanLyThamMy;Integrated Security=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Định nghĩa cột Id là khóa chính cho triệu bản ghi
            modelBuilder.Entity<ProductDTO>().HasKey(p => p.Id);
            // Ánh xạ vào đúng tên bảng trong SQL
            modelBuilder.Entity<ProductDTO>().ToTable("Products");
        }
    }
}