using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Ordering.Application.Interfaces;
using TANDJLibrary.Ordering.Domain.Entities;

namespace TANDJLibrary.Ordering.Infrastructure.Persistence;

public class OrderingRepository(OrderingDbContext context) : IOrderingRepository
{
    public async Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken ct = default) =>
        await context.Orders.Include(o => o.OrderLines).FirstOrDefaultAsync(o => o.OrderId == orderId, ct);

    public async Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default) =>
        await context.Orders.Include(o => o.OrderLines).Where(o => o.UserId == userId).OrderByDescending(o => o.OrderDate).ToListAsync(ct);

    public async Task AddOrderAsync(Order order, CancellationToken ct = default) =>
        await context.Orders.AddAsync(order, ct);

    public Task UpdateOrderAsync(Order order, CancellationToken ct = default)
    {
        context.Orders.Update(order);
        return Task.CompletedTask;
    }

    public async Task<Cart?> GetCartByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await context.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public async Task AddCartAsync(Cart cart, CancellationToken ct = default) =>
        await context.Carts.AddAsync(cart, ct);

    public async Task AddCartItemAsync(CartItem item, CancellationToken ct = default) =>
        await context.CartItems.AddAsync(item, ct);

    public async Task<Cart> GetOrCreateCartAsync(Guid userId, CancellationToken ct = default)
    {
        var cart = await GetCartByUserIdAsync(userId, ct);
        if (cart is not null)
            return cart;

        cart = new Cart { CartId = Guid.NewGuid(), UserId = userId };
        await AddCartAsync(cart, ct);

        try
        {
            await SaveChangesAsync(ct);
            return cart;
        }
        catch (DbUpdateException)
        {
            return (await GetCartByUserIdAsync(userId, ct))!;
        }
    }

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
