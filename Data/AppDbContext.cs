using InventoryOrderApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().Ignore(o => o.Total);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Sku = "JUICE-001", Name = "Orange Juice 1L", Price = 1.80m, StockQuantity = 120 },
            new Product { Id = 2, Sku = "JUICE-002", Name = "Apple Juice 1L", Price = 1.75m, StockQuantity = 85 });
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Sample Customer", Email = "customer@example.com" });
    }
}
