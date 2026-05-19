using TANDJLibrary.Catalog.Domain.ValueObjects;

namespace TANDJLibrary.Catalog.Domain.Entities;

public class Book
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();

    public Money PriceMoney => new(Price);
    public StockLevel Stock => new(StockQuantity);

    public bool CanReserve(int quantity) => Stock.CanReserve(quantity);

    public void Reserve(int quantity)
    {
        var stock = new StockLevel(StockQuantity);
        stock.Reserve(quantity);
        StockQuantity = stock.Quantity;
    }

    public void Release(int quantity)
    {
        var stock = new StockLevel(StockQuantity);
        stock.Release(quantity);
        StockQuantity = stock.Quantity;
    }

    public void Sell(int quantity) => Reserve(quantity);
}
