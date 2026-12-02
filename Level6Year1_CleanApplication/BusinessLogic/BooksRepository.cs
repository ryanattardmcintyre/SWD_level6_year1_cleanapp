using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
   using Level6Year1_CleanApplication.Data.Context;
    using Level6Year1_CleanApplication.Data.Models;
    using Microsoft.EntityFrameworkCore;
namespace Level6Year1_CleanApplication.BusinessLogic
{
 

    public class BooksRepository
    {
        private readonly LibraryDbContext _db;

        public BooksRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public void Add(Book book)
        {
            _db.Books.Add(book);
        }

        public Task<bool> ExistsAsync(string title, string author, string categoryName)
        {
            return _db.Books.AnyAsync(book =>
                book.Title == title &&
                book.Author == author &&
                book.Category.Name == categoryName);
        }

        public Task<List<Book>> GetAllAsync()
        {
            return _db.Books
                .AsNoTracking()
                .Include(book => book.Category)
                .Include(book => book.Reservations)
                .OrderBy(book => book.Title)
                .ToListAsync();
        }
    }
}
