using Microsoft.EntityFrameworkCore;
using Admin_Api.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<User> Users { get; set; } 
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
}