using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TANDJLibrary.Ordering.Application.Interfaces;
using TANDJLibrary.Shared.Exceptions;

namespace TANDJLibrary.Ordering.Infrastructure.Catalog;

public class HttpBookCatalogClient(HttpClient httpClient, IConfiguration configuration) : IBookCatalogClient
{
    public async Task<decimal> GetBookPriceAsync(Guid bookId, CancellationToken ct = default)
    {
        var baseUrl = configuration["CatalogApi:BaseUrl"] ?? "http://localhost:5001";
        var response = await httpClient.GetAsync($"{baseUrl.TrimEnd('/')}/api/books/{bookId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new NotFoundException($"Book {bookId} was not found in catalog.");

        if (!response.IsSuccessStatusCode)
            throw new DomainException($"Catalog service returned {(int)response.StatusCode} for book {bookId}.");

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        if (!doc.RootElement.TryGetProperty("price", out var priceElement))
            throw new DomainException($"Catalog response for book {bookId} has no price.");

        return priceElement.GetDecimal();
    }
}
