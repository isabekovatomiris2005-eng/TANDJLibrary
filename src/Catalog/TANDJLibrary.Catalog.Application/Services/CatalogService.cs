using TANDJLibrary.Catalog.Application.DTOs;
using TANDJLibrary.Catalog.Application.Interfaces;
using TANDJLibrary.Catalog.Domain.Entities;
using TANDJLibrary.Shared.Exceptions;

namespace TANDJLibrary.Catalog.Application.Services;

public class CatalogService(ICatalogRepository repository, ICacheService cache)
{
    private static string BookCacheKey(Guid id) => $"book:{id}";

    public async Task<IReadOnlyList<BookDto>> GetAllBooksAsync(BookSearchFilter? filter, CancellationToken ct = default)
    {
        var books = await repository.GetAllAsync(filter, ct);
        return books.Select(MapToDto).ToList();
    }

    public async Task<BookDto> GetBookByIdAsync(Guid id, CancellationToken ct = default)
    {
        var cached = await cache.GetAsync<BookDto>(BookCacheKey(id), ct);
        if (cached is not null) return cached;

        var book = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Book {id} not found.");

        var dto = MapToDto(book);
        await cache.SetAsync(BookCacheKey(id), dto, TimeSpan.FromHours(1), ct);
        return dto;
    }

    public async Task<BookDto> CreateBookAsync(CreateBookRequest request, CancellationToken ct = default)
    {
        var book = new Book
        {
            BookId = Guid.NewGuid(),
            Title = request.Title,
            Author = request.Author,
            ISBN = request.ISBN,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            Description = request.Description,
            PublishedDate = request.PublishedDate
        };
        await repository.AddAsync(book, ct);
        await repository.SaveChangesAsync(ct);
        return MapToDto(book);
    }

    public async Task<BookDto> UpdateBookAsync(Guid id, UpdateBookRequest request, CancellationToken ct = default)
    {
        var book = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Book {id} not found.");

        book.Title = request.Title;
        book.Author = request.Author;
        book.ISBN = request.ISBN;
        book.Price = request.Price;
        book.StockQuantity = request.StockQuantity;
        book.Description = request.Description;
        book.PublishedDate = request.PublishedDate;

        await repository.UpdateAsync(book, ct);
        await repository.SaveChangesAsync(ct);
        await cache.RemoveAsync(BookCacheKey(id), ct);
        return MapToDto(book);
    }

    public async Task DeleteBookAsync(Guid id, CancellationToken ct = default)
    {
        _ = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Book {id} not found.");
        await repository.DeleteAsync(id, ct);
        await repository.SaveChangesAsync(ct);
        await cache.RemoveAsync(BookCacheKey(id), ct);
    }

    public async Task ReserveInventoryAsync(Guid orderId, Guid[] bookIds, int[] quantities, CancellationToken ct = default)
    {
        for (var i = 0; i < bookIds.Length; i++)
        {
            var book = await repository.GetByIdAsync(bookIds[i], ct)
                ?? throw new NotFoundException($"Book {bookIds[i]} not found.");
            if (!book.CanReserve(quantities[i]))
                throw new DomainException($"Insufficient stock for book {book.Title}.");
            book.Reserve(quantities[i]);
            await repository.UpdateAsync(book, ct);
            await cache.RemoveAsync(BookCacheKey(book.BookId), ct);
        }
        await repository.SaveChangesAsync(ct);
    }

    public async Task ReleaseInventoryAsync(Guid[] bookIds, int[] quantities, CancellationToken ct = default)
    {
        for (var i = 0; i < bookIds.Length; i++)
        {
            var book = await repository.GetByIdAsync(bookIds[i], ct);
            if (book is null) continue;
            book.Release(quantities[i]);
            await repository.UpdateAsync(book, ct);
            await cache.RemoveAsync(BookCacheKey(book.BookId), ct);
        }
        await repository.SaveChangesAsync(ct);
    }

    private static BookDto MapToDto(Book book) => new(
        book.BookId, book.Title, book.Author, book.ISBN, book.Price,
        book.StockQuantity, book.Description, book.PublishedDate,
        book.BookCategories.Select(bc => bc.Category?.Name ?? string.Empty));
}
