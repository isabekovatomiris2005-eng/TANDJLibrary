using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Catalog.Domain.Entities;

namespace TANDJLibrary.Catalog.Infrastructure.Persistence;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(e =>
        {
            e.HasKey(b => b.BookId);
            e.Property(b => b.Title).HasMaxLength(300).IsRequired();
            e.Property(b => b.Author).HasMaxLength(200).IsRequired();
            e.Property(b => b.ISBN).HasMaxLength(20).IsRequired();
            e.Property(b => b.Price).HasPrecision(18, 2);
            e.Property(b => b.StockQuantity).IsRequired();
            e.HasCheckConstraint("CK_Book_StockQuantity", "\"StockQuantity\" >= 0");
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.HasKey(c => c.CategoryId);
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<BookCategory>(e =>
        {
            e.HasKey(bc => new { bc.BookId, bc.CategoryId });
            e.HasOne(bc => bc.Book).WithMany(b => b.BookCategories).HasForeignKey(bc => bc.BookId);
            e.HasOne(bc => bc.Category).WithMany(c => c.BookCategories).HasForeignKey(bc => bc.CategoryId);
        });
    }
}
