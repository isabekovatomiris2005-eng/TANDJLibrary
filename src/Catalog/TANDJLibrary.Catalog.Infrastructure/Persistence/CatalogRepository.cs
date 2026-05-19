using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Catalog.Application.DTOs;
using TANDJLibrary.Catalog.Application.Interfaces;
using TANDJLibrary.Catalog.Domain.Entities;

namespace TANDJLibrary.Catalog.Infrastructure.Persistence;

public class CatalogRepository(CatalogDbContext context) : ICatalogRepository
{
    public async Task<IReadOnlyList<Book>> GetAllAsync(BookSearchFilter? filter, CancellationToken ct = default)
    {
        var query = context.Books
            .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
            .AsQueryable();

        if (filter is not null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Title))
                query = query.Where(b => b.Title.Contains(filter.Title));
            if (!string.IsNullOrWhiteSpace(filter.Author))
                query = query.Where(b => b.Author.Contains(filter.Author));
            if (filter.CategoryId.HasValue)
                query = query.Where(b => b.BookCategories.Any(bc => bc.CategoryId == filter.CategoryId));
            if (filter.PriceMin.HasValue)
                query = query.Where(b => b.Price >= filter.PriceMin);
            if (filter.PriceMax.HasValue)
                query = query.Where(b => b.Price <= filter.PriceMax);
        }

        return await query.OrderBy(b => b.Title).ToListAsync(ct);
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Books
            .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
            .FirstOrDefaultAsync(b => b.BookId == id, ct);

    public async Task AddAsync(Book book, CancellationToken ct = default) =>
        await context.Books.AddAsync(book, ct);

    public Task UpdateAsync(Book book, CancellationToken ct = default)
    {
        context.Books.Update(book);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var book = await context.Books.FindAsync([id], ct);
        if (book is not null) context.Books.Remove(book);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
