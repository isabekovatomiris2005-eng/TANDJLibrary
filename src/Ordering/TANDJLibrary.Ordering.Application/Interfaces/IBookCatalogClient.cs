namespace TANDJLibrary.Ordering.Application.Interfaces;

public interface IBookCatalogClient
{
    Task<decimal> GetBookPriceAsync(Guid bookId, CancellationToken ct = default);
}
