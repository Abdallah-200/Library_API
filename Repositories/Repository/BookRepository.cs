using Library_API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Library_API.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _db;

        public BookRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Book> GetAll()
        {
            return _db.Books.AsNoTracking().ToList();
        }

        public Book GetById(int id)
        {
            return _db.Books.FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            _db.Books.Add(book);
        }

        public void Update(Book book)
        {
            _db.Books.Update(book);
        }

        public void Delete(int id)
        {
            var book = _db.Books.Find(id);
            if (book != null)
                _db.Books.Remove(book);
        }

        public bool Save()
        {
            return _db.SaveChanges() > 0;
        }
        
        public IEnumerable<Book> GetAvailableBooks()
        {
            return _db.Books
                .Where(b => !_db.BorrowRecords.Any(r => r.BookId == b.Id && r.ReturnDate == null))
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

        public IEnumerable<Book> GetBooksByAuthor(int authorId)
        {
            return _db.Books
                .Where(b => b.AuthorId == authorId)
                .AsNoTracking()
                .ToList();
        }

      
        public IEnumerable<Book> Search(string keyword)
        {
            return _db.Books
                .Where(b => b.Title.Contains(keyword))
                .AsNoTracking()
                .ToList();
        }



        public bool BorrowBook(int bookId, int borrowerId)
        {
            var alreadyBorrowed = _db.BorrowRecords
                .Any(r => r.BookId == bookId && r.ReturnDate == null);

            if (alreadyBorrowed)
                return false;

            var record = new BorrowRecord
            {
                BookId = bookId,
                BorrowerId = borrowerId,
                BorrowDate = System.DateTime.UtcNow
            };

            _db.BorrowRecords.Add(record);
            return Save();
        }

           
        public bool ReturnBook(int bookId, int borrowerId)
        {
            var record = _db.BorrowRecords
                .FirstOrDefault(r => r.BookId == bookId && r.BorrowerId == borrowerId && r.ReturnDate == null);

            if (record == null)
                return false;

            record.ReturnDate = System.DateTime.UtcNow;
            return Save();
        }

    }
}
