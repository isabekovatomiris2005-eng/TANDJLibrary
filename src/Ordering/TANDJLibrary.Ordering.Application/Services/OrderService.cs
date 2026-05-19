using MassTransit;
using TANDJLibrary.Ordering.Application.DTOs;
using TANDJLibrary.Ordering.Application.Interfaces;
using TANDJLibrary.Ordering.Domain.Entities;
using TANDJLibrary.Ordering.Domain.Enums;
using TANDJLibrary.Shared.Contracts.Events;
using TANDJLibrary.Shared.Exceptions;

namespace TANDJLibrary.Ordering.Application.Services;

public class OrderService(IOrderingRepository repository, IBookCatalogClient catalogClient, IPublishEndpoint publishEndpoint)
{
    public async Task<OrderDto> PlaceOrderAsync(Guid userId, PlaceOrderRequest request, CancellationToken ct = default)
    {
        if (userId == Guid.Empty)
            throw new ValidationException("Invalid user id.");

        var lines = request.Lines.ToList();
        if (lines.Count == 0)
            throw new ValidationException("Order must contain at least one line.");

        if (lines.GroupBy(l => l.BookId).Any(g => g.Count() > 1))
            throw new DomainException("Duplicate books in order are not allowed.");

        var order = Order.CreateOrder(userId, lines.Select(l => (l.BookId, l.Quantity, l.Price)));
        await repository.AddOrderAsync(order, ct);
        await repository.SaveChangesAsync(ct);

        await publishEndpoint.Publish(new OrderPlacedEvent
        {
            OrderId = order.OrderId,
            UserId = userId,
            BookIds = order.OrderLines.Select(l => l.BookId).ToArray(),
            Quantities = order.OrderLines.Select(l => l.Quantity).ToArray(),
            TotalPrice = order.TotalPrice
        }, ct);

        return MapToDto(order);
    }

    public async Task<OrderDto> PlaceOrderFromCartAsync(Guid userId, CancellationToken ct = default)
    {
        var cart = await repository.GetCartByUserIdAsync(userId, ct);
        if (cart is null || cart.CartItems.Count == 0)
            throw new ValidationException("Cart is empty. Add books with POST /api/cart, then place the order.");

        var lines = new List<OrderLineRequest>();
        foreach (var item in cart.CartItems.ToList())
        {
            var price = await catalogClient.GetBookPriceAsync(item.BookId, ct);
            lines.Add(new OrderLineRequest(item.BookId, item.Quantity, price));
        }

        var order = await PlaceOrderAsync(userId, new PlaceOrderRequest(lines), ct);

        cart.CartItems.Clear();
        await repository.SaveChangesAsync(ct);

        return order;
    }

    public async Task CompleteOrderAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await repository.GetOrderByIdAsync(orderId, ct)
            ?? throw new NotFoundException($"Order {orderId} not found.");
        order.CompleteOrder();
        await repository.UpdateOrderAsync(order, ct);
        await repository.SaveChangesAsync(ct);

        await publishEndpoint.Publish(new OrderCompletedEvent
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            CompletionDate = DateTime.UtcNow
        }, ct);
    }

    public async Task FailOrderAsync(Guid orderId, string reason, CancellationToken ct = default)
    {
        var order = await repository.GetOrderByIdAsync(orderId, ct)
            ?? throw new NotFoundException($"Order {orderId} not found.");
        order.FailOrder(reason);
        await repository.UpdateOrderAsync(order, ct);
        await repository.SaveChangesAsync(ct);
    }

    public async Task<OrderDto> GetOrderByIdAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await repository.GetOrderByIdAsync(orderId, ct)
            ?? throw new NotFoundException($"Order {orderId} not found.");
        return MapToDto(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default)
    {
        var orders = await repository.GetUserOrdersAsync(userId, ct);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<CartDto> GetCartAsync(Guid userId, CancellationToken ct = default)
    {
        var cart = await repository.GetOrCreateCartAsync(userId, ct);
        return MapCart(cart);
    }

    public async Task<CartDto> AddToCartAsync(Guid userId, AddToCartRequest request, CancellationToken ct = default)
    {
        if (request.BookId == Guid.Empty)
            throw new ValidationException("bookId is required. Copy it from GET /api/books.");

        if (request.Quantity <= 0)
            throw new ValidationException("Quantity must be greater than zero.");

        var cart = await repository.GetOrCreateCartAsync(userId, ct);
        var existing = cart.CartItems.FirstOrDefault(i => i.BookId == request.BookId);

        if (existing is not null)
            existing.Quantity += request.Quantity;
        else
            await repository.AddCartItemAsync(new CartItem
            {
                CartItemId = Guid.NewGuid(),
                CartId = cart.CartId,
                BookId = request.BookId,
                Quantity = request.Quantity
            }, ct);

        await repository.SaveChangesAsync(ct);

        var updated = await repository.GetCartByUserIdAsync(userId, ct) ?? cart;
        return MapCart(updated);
    }

    public async Task<CartDto> RemoveFromCartAsync(Guid userId, Guid bookId, CancellationToken ct = default)
    {
        var cart = await repository.GetCartByUserIdAsync(userId, ct)
            ?? throw new NotFoundException("Cart not found.");
        cart.RemoveItem(bookId);
        await repository.SaveChangesAsync(ct);
        return MapCart(cart);
    }

    private static CartDto MapCart(Cart cart) =>
        new(cart.CartId, cart.UserId, cart.CartItems.Select(i => new CartItemDto(i.BookId, i.Quantity)).ToList());

    private static OrderDto MapToDto(Order order) => new(
        order.OrderId, order.UserId, order.OrderDate, order.TotalPrice, order.Status,
        order.FailureReason,
        order.OrderLines.Select(l => new OrderLineDto(l.OrderLineId, l.BookId, l.Quantity, l.Price, l.SubTotal)));
}
