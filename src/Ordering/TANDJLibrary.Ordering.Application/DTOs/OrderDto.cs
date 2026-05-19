using TANDJLibrary.Ordering.Domain.Enums;

namespace TANDJLibrary.Ordering.Application.DTOs;

public record OrderLineDto(Guid OrderLineId, Guid BookId, int Quantity, decimal Price, decimal SubTotal);
public record OrderDto(Guid OrderId, Guid UserId, DateTime OrderDate, decimal TotalPrice, OrderStatus Status, string? FailureReason, IEnumerable<OrderLineDto> Lines);
public record PlaceOrderRequest(IEnumerable<OrderLineRequest> Lines);
public record OrderLineRequest(Guid BookId, int Quantity, decimal Price);
public record CartDto(Guid CartId, Guid UserId, IEnumerable<CartItemDto> Items);
public record CartItemDto(Guid BookId, int Quantity);
public record AddToCartRequest(Guid BookId, int Quantity);
