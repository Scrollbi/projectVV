using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace project2.Models
{
    public partial class DatabaseContext : DbContext
    {
        public DatabaseContext()
        {
        }

        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-O8HRGKV;Database=Database;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Product__3214EC07AE961C55");

                entity.ToTable("Product");

                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Discount).HasColumnType("decimal(5, 2)");
                entity.Property(e => e.ImagePath).HasMaxLength(255);
                entity.Property(e => e.Manufacturer).HasMaxLength(255);
                entity.Property(e => e.Name).HasMaxLength(255);
                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__User__3214EC07C1902892");

                entity.ToTable("User");

                entity.HasIndex(e => e.Login, "UQ__User__5E55825BB7E6E1B1").IsUnique();

                entity.Property(e => e.FullName).HasMaxLength(255);
                entity.Property(e => e.Login).HasMaxLength(100);
                entity.Property(e => e.Password).HasMaxLength(100);
                entity.Property(e => e.Role).HasMaxLength(50);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}