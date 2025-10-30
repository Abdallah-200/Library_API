using Library_API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Library_API.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly LibraryDbContext _db;

        public CategoryRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Category> GetAll()
        {
            return _db.Categories.AsNoTracking().ToList();
        }

        public Category GetById(int id)
        {
            return _db.Categories.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Category> Search(string name)
        {
            return _db.Categories
                .Where(c => c.Name.Contains(name))
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<Book> GetBooksByCategory(int categoryId)
        {
            return _db.Books
                .Where(b => b.CategoryId == categoryId)
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<object> GetTopCategories()
        {
            return _db.Categories
                .Select(c => new
                {
                    CategoryName = c.Name,
                    BooksCount = _db.Books.Count(b => b.CategoryId == c.Id)
                })
                .OrderByDescending(x => x.BooksCount)
                .ToList();
        }

        public void Add(Category category)
        {
            _db.Categories.Add(category);
        }

        public void Update(Category category)
        {
            _db.Categories.Update(category);
        }

        public void Delete(int id)
        {
            var category = _db.Categories.Find(id);
            if (category != null)
                _db.Categories.Remove(category);
        }

        public bool Save()
        {
            return _db.SaveChanges() > 0;
        }
    }
}
