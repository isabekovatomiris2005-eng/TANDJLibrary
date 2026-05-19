namespace TANDJLibrary.Catalog.Domain.ValueObjects;

public sealed class StockLevel
{
    public int Quantity { get; private set; }

    public StockLevel(int quantity)
    {
        if (quantity < 0) throw new ArgumentException("Stock cannot be negative.");
        Quantity = quantity;
    }

    public bool CanReserve(int quantity) => quantity > 0 && Quantity >= quantity;

    public void Reserve(int quantity)
    {
        if (!CanReserve(quantity))
            throw new InvalidOperationException($"Cannot reserve {quantity} units. Available: {Quantity}.");
        Quantity -= quantity;
    }

    public void Release(int quantity)
    {
        if (quantity < 0) throw new ArgumentException("Release quantity must be positive.");
        Quantity += quantity;
    }

    public void Sell(int quantity) => Reserve(quantity);
}
