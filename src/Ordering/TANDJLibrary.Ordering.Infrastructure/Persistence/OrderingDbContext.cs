using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Ordering.Domain.Entities;

namespace TANDJLibrary.Ordering.Infrastructure.Persistence;

public class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(o => o.OrderId);
            e.Property(o => o.TotalPrice).HasPrecision(18, 2);
            e.HasMany(o => o.OrderLines).WithOne(l => l.Order).HasForeignKey(l => l.OrderId);
        });

        modelBuilder.Entity<OrderLine>(e =>
        {
            e.HasKey(l => l.OrderLineId);
            e.Property(l => l.Price).HasPrecision(18, 2);
            e.Ignore(l => l.SubTotal);
        });

        modelBuilder.Entity<Cart>(e =>
        {
            e.HasKey(c => c.CartId);
            e.HasIndex(c => c.UserId).IsUnique();
            e.HasMany(c => c.CartItems).WithOne(i => i.Cart).HasForeignKey(i => i.CartId);
        });

        modelBuilder.Entity<CartItem>(e =>
        {
            e.HasKey(i => i.CartItemId);
            e.HasIndex(i => new { i.CartId, i.BookId }).IsUnique();
        });
    }
}
