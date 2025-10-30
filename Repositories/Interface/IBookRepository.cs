using Library_API.Models;
using System.Collections.Generic;

namespace Library_API.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
        bool Save();
        IEnumerable<Book> GetAvailableBooks();
        IEnumerable<Book> GetBooksByCategory(int categoryId);
        IEnumerable<Book> GetBooksByAuthor(int authorId);
        IEnumerable<Book> Search(string keyword);
        bool BorrowBook(int bookId, int borrowerId);
        bool ReturnBook(int bookId, int borrowerId);
    }
}
