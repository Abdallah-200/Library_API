using Library_API.Models;
using System.Collections.Generic;

namespace Library_API.Repositories
{
    public interface IBorrowRecordRepository
    {
        IEnumerable<BorrowRecord> GetAll();
        BorrowRecord GetById(int id);
        IEnumerable<Book> GetBorrowedBooks(int borrowerId);
        IEnumerable<object> GetBorrowerHistory(int borrowerId);
        bool BorrowBook(int bookId, int borrowerId);
        bool ReturnBook(int bookId, int borrowerId);
        void Add(BorrowRecord record);
        void Delete(int id);
        bool Save();
    }
}
