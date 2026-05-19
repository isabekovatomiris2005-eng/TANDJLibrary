using Microsoft.EntityFrameworkCore;
using TANDJLibrary.Catalog.Domain.Entities;

namespace TANDJLibrary.Catalog.Infrastructure.Persistence;

public static class CatalogSeeder
{
    public static async Task SeedAsync(CatalogDbContext context)
    {
        if (await context.Books.AnyAsync()) return;

        var fiction = new Category { CategoryId = Guid.NewGuid(), Name = "Fiction" };
        var science = new Category { CategoryId = Guid.NewGuid(), Name = "Science" };
        var history = new Category { CategoryId = Guid.NewGuid(), Name = "History" };
        context.Categories.AddRange(fiction, science, history);

        var books = new List<(string Title, string Author, string ISBN, decimal Price, int Stock, string Desc, DateTime Date, Category Cat)>
        {
            ("The Great Gatsby", "F. Scott Fitzgerald", "978-0743273565", 12.99m, 50, "Classic American novel", new DateTime(1925, 4, 10), fiction),
            ("1984", "George Orwell", "978-0451524935", 14.50m, 40, "Dystopian masterpiece", new DateTime(1949, 6, 8), fiction),
            ("To Kill a Mockingbird", "Harper Lee", "978-0061120084", 11.25m, 35, "Southern Gothic novel", new DateTime(1960, 7, 11), fiction),
            ("Pride and Prejudice", "Jane Austen", "978-0141439518", 9.99m, 60, "Romantic classic", new DateTime(1813, 1, 28), fiction),
            ("The Catcher in the Rye", "J.D. Salinger", "978-0316769488", 13.75m, 30, "Coming-of-age story", new DateTime(1951, 7, 16), fiction),
            ("A Brief History of Time", "Stephen Hawking", "978-0553380163", 18.99m, 25, "Cosmology for everyone", new DateTime(1988, 4, 1), science),
            ("Sapiens", "Yuval Noah Harari", "978-0062316097", 16.50m, 45, "History of humankind", new DateTime(2011, 1, 1), history),
            ("The Selfish Gene", "Richard Dawkins", "978-0192860927", 15.25m, 20, "Evolutionary biology", new DateTime(1976, 1, 1), science),
            ("Guns, Germs, and Steel", "Jared Diamond", "978-0393317558", 17.00m, 28, "Geographic determinism", new DateTime(1997, 3, 1), history),
            ("The Hobbit", "J.R.R. Tolkien", "978-0547928227", 14.99m, 55, "Fantasy adventure", new DateTime(1937, 9, 21), fiction),
            ("Dune", "Frank Herbert", "978-0441172719", 15.99m, 38, "Epic science fiction", new DateTime(1965, 8, 1), science),
            ("The Da Vinci Code", "Dan Brown", "978-0307474278", 10.99m, 42, "Mystery thriller", new DateTime(2003, 3, 18), fiction),
            ("Thinking, Fast and Slow", "Daniel Kahneman", "978-0374533557", 19.50m, 22, "Behavioral economics", new DateTime(2011, 10, 25), science),
            ("The Art of War", "Sun Tzu", "978-0141395845", 8.99m, 70, "Ancient military strategy", new DateTime(500, 1, 1), history),
            ("Clean Code", "Robert C. Martin", "978-0132350884", 42.99m, 15, "Software craftsmanship", new DateTime(2008, 8, 1), science)
        };

        foreach (var (title, author, isbn, price, stock, desc, date, cat) in books)
        {
            var book = new Book
            {
                BookId = Guid.NewGuid(),
                Title = title,
                Author = author,
                ISBN = isbn,
                Price = price,
                StockQuantity = stock,
                Description = desc,
                PublishedDate = DateTime.SpecifyKind(date, DateTimeKind.Utc)
            };
            context.Books.Add(book);
            context.BookCategories.Add(new BookCategory { BookId = book.BookId, CategoryId = cat.CategoryId, Book = book, Category = cat });
        }

        await context.SaveChangesAsync();
    }
}
