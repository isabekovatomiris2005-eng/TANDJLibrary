namespace TANDJLibrary.Ordering.Domain.Entities;

public class Cart
{
    public Guid CartId { get; set; }
    public Guid UserId { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public void AddItem(Guid bookId, int quantity)
    {
        var existing = CartItems.FirstOrDefault(i => i.BookId == bookId);
        if (existing is not null)
            existing.Quantity += quantity;
        else
            CartItems.Add(new CartItem { CartItemId = Guid.NewGuid(), CartId = CartId, BookId = bookId, Quantity = quantity });
    }

    public void RemoveItem(Guid bookId)
    {
        var items = CartItems.Where(i => i.BookId == bookId).ToList();
        foreach (var item in items)
            CartItems.Remove(item);
    }
}
