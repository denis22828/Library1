using Library1.Data;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Proverka na vurzkata s bazata danni...");

// ⚠️ Smeni s tvoya realen connection string
var connectionString =
@"Server=(localdb)\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;";

// Syzdavame DbContext options
var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseSqlServer(connectionString)
    .Options;

// Syzdavame context s options
using LibraryDbContext db = new LibraryDbContext(options);

// Proverka za vurzka
if (db.Database.CanConnect())
{
    Console.WriteLine("Uspeshno svurzvane!");

    var allBooks = db.Books
        .Select(b => new
        {
            b.Title,
            b.Year,
            AuthorName = b.Author.Name
        })
        .ToList();

    Console.WriteLine($"\nNamereni knigi: {allBooks.Count}");
    Console.WriteLine("--------------------------------------");

    foreach (var book in allBooks)
    {
        Console.WriteLine($"Kniga: \"{book.Title}\" | Godina: {book.Year} | Avtor: {book.AuthorName}");
    }
}
else
{
    Console.WriteLine("Greshka pri svurzvane s bazata danni!");
}

Console.WriteLine("\nNatistnete klavish za kraj...");
Console.ReadKey();
