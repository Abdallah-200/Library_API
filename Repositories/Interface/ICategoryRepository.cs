using Library_API.Models;
using System.Collections.Generic;

namespace Library_API.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();
        Category GetById(int id);
        IEnumerable<Category> Search(string name);
        IEnumerable<Book> GetBooksByCategory(int categoryId);
        IEnumerable<object> GetTopCategories();
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
        bool Save();
    }
}
