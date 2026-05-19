namespace TANDJLibrary.Catalog.Domain.Entities;

public class Category
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
}
