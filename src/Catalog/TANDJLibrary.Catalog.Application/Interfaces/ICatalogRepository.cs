using TANDJLibrary.Catalog.Application.DTOs;
using TANDJLibrary.Catalog.Domain.Entities;

namespace TANDJLibrary.Catalog.Application.Interfaces;

public interface ICatalogRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(BookSearchFilter? filter, CancellationToken ct = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Book book, CancellationToken ct = default);
    Task UpdateAsync(Book book, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
