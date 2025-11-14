using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Models;

namespace OnlineStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Product configuration
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // Order configuration
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            // OrderItem configuration
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasPrecision(18, 2);

            // Review configuration
            builder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Feedback configuration
            builder.Entity<Feedback>()
                .HasOne(f => f.User)
                .WithMany(u => u.Feedbacks)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            // Seed categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Электроника", Description = "Электронные товары и устройства" },
                new Category { Id = 2, Name = "Одежда", Description = "Одежда и аксессуары" },
                new Category { Id = 3, Name = "Книги", Description = "Книги и печатные издания" },
                new Category { Id = 4, Name = "Спорт", Description = "Спортивные товары и оборудование" }
            );

            // Seed products
            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Ноутбук Pro", Description = "Мощный ноутбук для работы", Price = 1500.00m, Stock = 10, CategoryId = 1 },
                new Product { Id = 2, Name = "Смартфон X", Description = "Современный смартфон", Price = 800.00m, Stock = 20, CategoryId = 1 },
                new Product { Id = 3, Name = "Футболка", Description = "Хлопковая футболка", Price = 25.00m, Stock = 50, CategoryId = 2 },
                new Product { Id = 4, Name = "Джинсы", Description = "Классические джинсы", Price = 60.00m, Stock = 30, CategoryId = 2 },
                new Product { Id = 5, Name = "C# для начинающих", Description = "Учебник по C#", Price = 35.00m, Stock = 15, CategoryId = 3 },
                new Product { Id = 6, Name = "Гантели 10кг", Description = "Пара гантелей", Price = 45.00m, Stock = 25, CategoryId = 4 }
            );
        }
    }
}
