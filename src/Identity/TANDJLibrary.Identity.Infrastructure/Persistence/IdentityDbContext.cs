using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Identity.Domain.Entities;

namespace TANDJLibrary.Identity.Infrastructure.Persistence;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.UserId);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(256).IsRequired();
            e.HasMany(u => u.RefreshTokens).WithOne(t => t.User).HasForeignKey(t => t.UserId);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasKey(t => t.TokenId);
            e.HasIndex(t => t.UserId);
            e.Property(t => t.Token).HasMaxLength(512).IsRequired();
        });
    }
}
