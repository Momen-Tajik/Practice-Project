using Clean_arch.Domain.OrderAggregate;
using Clean_arch.Domain.Orders;
using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.Products;
using Clean_arch.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Clean_arch.Infrastructure.Persistent.EF;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .OwnsOne(p => p.Price, price =>
            {
                price.Property(p => p.RialValue)
                    .HasColumnName("Price")
                    .IsRequired();
            });

        modelBuilder.Entity<User>()
            .OwnsOne(u => u.PhoneNumber, phone =>
            {
                phone.Property(p => p.Value)
                    .HasColumnName("PhoneNumber")
                    .IsRequired();
            });

        modelBuilder.Entity<OrderItem>()
            .OwnsOne(i => i.Price, price =>
            {
                price.Property(p => p.RialValue)
                    .HasColumnName("Price")
                    .IsRequired();
            });
    }
}