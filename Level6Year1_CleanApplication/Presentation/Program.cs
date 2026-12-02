using Level6Year1_CleanApplication.BusinessLogic;
using Level6Year1_CleanApplication.Data.Context;
using Level6Year1_CleanApplication.Data.Models;
using Microsoft.EntityFrameworkCore;

const string connectionString =
    @"Server=.\SQLEXPRESS;Database=LibraryReservationsDb;Integrated Security=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new LibraryDbContext(options);
await db.Database.EnsureCreatedAsync();

var booksRepository = new BooksRepository(db);
var categoriesRepository = new CategoriesRepository(db);

const string categoryName = "Fantasy";
const string title = "The Hobbit";
const string author = "J. R. R. Tolkien";

if (!await booksRepository.ExistsAsync(title, author, categoryName))
{
    var category = await categoriesRepository.GetByNameAsync(categoryName);

    if (category is null)
    {
        category = new Category { Name = categoryName };
        categoriesRepository.Add(category);
    }

    var book = new Book
    {
        Title = title,
        Author = author,
        Category = category
    };

    book.Reservations.Add(new Reservation
    {
        ReservedBy = "Alex",
        ReservedAt = DateTime.UtcNow
    });

    booksRepository.Add(book);
    await db.SaveChangesAsync();
}

Console.WriteLine("Categories");
foreach (var category in await categoriesRepository.GetAllAsync())
{
    Console.WriteLine($"  {category.Name}");
}

Console.WriteLine();
Console.WriteLine("Books");
foreach (var book in await booksRepository.GetAllAsync())
{
    Console.WriteLine($"  {book.Title} by {book.Author} ({book.Category.Name})");

    foreach (var reservation in book.Reservations)
    {
        Console.WriteLine($"    Reserved by {reservation.ReservedBy}");
    }
}