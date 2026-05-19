using TANDJLibrary.Ordering.Domain.Enums;

namespace TANDJLibrary.Ordering.Domain.Entities;

public class Order
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public string? FailureReason { get; set; }
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();

    public static Order CreateOrder(Guid userId, IEnumerable<(Guid BookId, int Quantity, decimal Price)> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0)
            throw new InvalidOperationException("Order must contain at least one line.");

        if (lineList.GroupBy(l => l.BookId).Any(g => g.Count() > 1))
            throw new InvalidOperationException("Duplicate books in order are not allowed.");

        var order = new Order
        {
            OrderId = Guid.NewGuid(),
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };

        foreach (var (bookId, quantity, price) in lineList)
        {
            order.OrderLines.Add(new OrderLine
            {
                OrderLineId = Guid.NewGuid(),
                OrderId = order.OrderId,
                BookId = bookId,
                Quantity = quantity,
                Price = price
            });
        }

        order.TotalPrice = order.OrderLines.Sum(l => l.SubTotal);
        return order;
    }

    public void CompleteOrder()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be completed.");
        Status = OrderStatus.Completed;
    }

    public void FailOrder(string reason)
    {
        Status = OrderStatus.Failed;
        FailureReason = reason;
    }
}
