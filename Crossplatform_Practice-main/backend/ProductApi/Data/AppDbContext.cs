using Microsoft.EntityFrameworkCore;
using ProductApi.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ProductApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        // 1. เพิ่ม DbSet ของ User เพื่อให้ Entity Framework จัดการตารางนี้ได้
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ตั้งค่าสำหรับ Product (ของเดิม)
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Description).HasMaxLength(1000);
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
            });

            // 2. เพิ่มการตั้งค่าสำหรับ User (แนะนำให้ใส่เพื่อความชัวร์ว่าชื่อคอลัมน์ตรงกับ DB)
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("user"); // ชื่อตารางใน Database

                entity.HasKey(e => e.UserId); // กำหนด Primary Key

                // แมปชื่อ Property ใน C# ให้ตรงกับชื่อคอลัมน์และขนาด (อิงจากภาพของคุณ)
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(30);
                entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(20);
                entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(20);
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(50);
                entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(10);
            });
        }
    }
}