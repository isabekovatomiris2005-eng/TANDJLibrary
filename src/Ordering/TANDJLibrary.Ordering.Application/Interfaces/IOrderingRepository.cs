using TANDJLibrary.Ordering.Domain.Entities;

namespace TANDJLibrary.Ordering.Application.Interfaces;

public interface IOrderingRepository
{
    Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default);
    Task AddOrderAsync(Order order, CancellationToken ct = default);
    Task UpdateOrderAsync(Order order, CancellationToken ct = default);
    Task<Cart?> GetCartByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Cart> GetOrCreateCartAsync(Guid userId, CancellationToken ct = default);
    Task AddCartAsync(Cart cart, CancellationToken ct = default);
    Task AddCartItemAsync(CartItem item, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
