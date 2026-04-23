// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed sample data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Electronic devices and gadgets" },
                new Category { Id = 2, Name = "Books", Description = "Physical and digital books" },
                new Category { Id = 3, Name = "Clothing", Description = "Apparel and accessories" }
            );

            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, CompanyName = "TechCorp Inc.", ContactName = "John Smith", Phone = "555-0101", Email = "john@techcorp.com", Address = "123 Tech Street, Silicon Valley" },
                new Supplier { Id = 2, CompanyName = "BookWorld Ltd.", ContactName = "Sarah Johnson", Phone = "555-0102", Email = "sarah@bookworld.com", Address = "456 Book Avenue, New York" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, StockQuantity = 50, CategoryId = 1, SupplierId = 1 },
                new Product { Id = 2, Name = "Programming Book", Description = "C# Programming Guide", Price = 49.99m, StockQuantity = 100, CategoryId = 2, SupplierId = 2 }
            );
        }
    }
}