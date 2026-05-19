using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using TANDJLibrary.Catalog.Application.DTOs;
using TANDJLibrary.Catalog.Application.Services;
using TANDJLibrary.Catalog.Domain.Entities;
using TANDJLibrary.Catalog.Infrastructure.Caching;
using TANDJLibrary.Catalog.Infrastructure.Persistence;

namespace TANDJLibrary.Catalog.Tests;

public class CatalogCacheTests
{
    [Fact]
    public async Task CacheService_FirstCall_QueriesDatabase()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var ctx = new CatalogDbContext(options);
        var book = new Book { BookId = Guid.NewGuid(), Title = "Test", Author = "A", ISBN = "1", Price = 10, StockQuantity = 5, PublishedDate = DateTime.UtcNow };
        ctx.Books.Add(book);
        await ctx.SaveChangesAsync();

        var repo = new CatalogRepository(ctx);
        var memory = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var cache = new RedisCacheService(memory);
        var service = new CatalogService(repo, cache);

        var result = await service.GetBookByIdAsync(book.BookId);
        result.Title.Should().Be("Test");
    }

    [Fact]
    public async Task CacheService_SecondCall_ReturnsCachedResult()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var ctx = new CatalogDbContext(options);
        var bookId = Guid.NewGuid();
        ctx.Books.Add(new Book { BookId = bookId, Title = "Cached", Author = "A", ISBN = "1", Price = 10, StockQuantity = 5, PublishedDate = DateTime.UtcNow });
        await ctx.SaveChangesAsync();

        var repoMock = new Mock<Catalog.Application.Interfaces.ICatalogRepository>();
        var callCount = 0;
        repoMock.Setup(r => r.GetByIdAsync(bookId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
            {
                callCount++;
                return new Book { BookId = bookId, Title = "Cached", Author = "A", ISBN = "1", Price = 10, StockQuantity = 5, PublishedDate = DateTime.UtcNow };
            });

        var memory = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var cache = new RedisCacheService(memory);
        var service = new CatalogService(repoMock.Object, cache);

        await service.GetBookByIdAsync(bookId);
        await service.GetBookByIdAsync(bookId);
        callCount.Should().Be(1);
    }

    [Fact]
    public async Task GetBooksByCategory_LINQ_FiltersCorrectly()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var ctx = new CatalogDbContext(options);
        var catId = Guid.NewGuid();
        var cat = new Category { CategoryId = catId, Name = "Sci-Fi" };
        var book1 = new Book { BookId = Guid.NewGuid(), Title = "Dune", Author = "Herbert", ISBN = "1", Price = 15, StockQuantity = 10, PublishedDate = DateTime.UtcNow };
        var book2 = new Book { BookId = Guid.NewGuid(), Title = "1984", Author = "Orwell", ISBN = "2", Price = 12, StockQuantity = 10, PublishedDate = DateTime.UtcNow };
        ctx.Categories.Add(cat);
        ctx.Books.AddRange(book1, book2);
        ctx.BookCategories.Add(new BookCategory { BookId = book1.BookId, CategoryId = catId, Book = book1, Category = cat });
        await ctx.SaveChangesAsync();

        var repo = new CatalogRepository(ctx);
        var memory = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        var service = new CatalogService(repo, new RedisCacheService(memory));

        var books = await service.GetAllBooksAsync(new BookSearchFilter(null, null, catId, null, null));
        books.Should().HaveCount(1);
        books[0].Title.Should().Be("Dune");
    }
}
