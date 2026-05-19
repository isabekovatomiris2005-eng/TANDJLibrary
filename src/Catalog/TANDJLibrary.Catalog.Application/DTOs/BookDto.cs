namespace TANDJLibrary.Catalog.Application.DTOs;

public record BookDto(
    Guid BookId,
    string Title,
    string Author,
    string ISBN,
    decimal Price,
    int StockQuantity,
    string Description,
    DateTime PublishedDate,
    IEnumerable<string> Categories);

public record CreateBookRequest(string Title, string Author, string ISBN, decimal Price, int StockQuantity, string Description, DateTime PublishedDate, IEnumerable<Guid>? CategoryIds);
public record UpdateBookRequest(string Title, string Author, string ISBN, decimal Price, int StockQuantity, string Description, DateTime PublishedDate);

public record BookSearchFilter(string? Title, string? Author, Guid? CategoryId, decimal? PriceMin, decimal? PriceMax);
