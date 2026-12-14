using Microsoft.EntityFrameworkCore;

const string connectionString =
    @"Server=.\SQLEXPRESS;Database=LibraryReservationsDb;Integrated Security=True;TrustServerCertificate=True;";

/*var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new LibraryDbContext(options);
await db.Database.EnsureCreatedAsync();*/
