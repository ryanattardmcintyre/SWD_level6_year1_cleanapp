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

    public class CategoriesRepository
    {
        private readonly LibraryDbContext _db;

        public CategoriesRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public void Add(Category category)
        {
            _db.Categories.Add(category);
        }

        public Task<Category?> GetByNameAsync(string name)
        {
            return _db.Categories.FirstOrDefaultAsync(category => category.Name == name);
        }

        public Task<List<Category>> GetAllAsync()
        {
            return _db.Categories
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .ToListAsync();
        }
    }
}
