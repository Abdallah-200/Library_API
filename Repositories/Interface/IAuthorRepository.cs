using Library_API.Models;
using System.Collections.Generic;

namespace Library_API.Repositories
{
    public interface IAuthorRepository
    {
        IEnumerable<Author> GetAll();
        Author GetById(int id);
        IEnumerable<Author> SearchAuthors(string name);
        IEnumerable<Book> GetBooksByAuthor(int authorId);
        void Add(Author author);
        void Update(Author author);
        void Delete(int id);
        bool Save();
    }
}
