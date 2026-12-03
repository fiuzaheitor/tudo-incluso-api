using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => c.Slug).IsUnique();
        modelBuilder.Entity<Item>().HasIndex(i => i.Slug).IsUnique();
        modelBuilder.Entity<Item>().HasOne(i => i.Category).WithMany(c => c.Items).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Review>().HasIndex(r => new { r.ItemId, r.UserId }).IsUnique();
        modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Item).WithMany().OnDelete(DeleteBehavior.SetNull);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<ItemType>().HaveConversion<string>();
        configurationBuilder.Properties<Role>().HaveConversion<string>();
        configurationBuilder.Properties<OrderStatus>().HaveConversion<string>();
        configurationBuilder.Properties<PaymentMethod>().HaveConversion<string>();
        configurationBuilder.Properties<ShippingMethod>().HaveConversion<string>();
        configurationBuilder.Properties<decimal>().HavePrecision(12, 2);
    }
}
