using Library_API.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Library_API.Repositories
{
    public class BorrowRecordRepository : IBorrowRecordRepository
    {
        private readonly LibraryDbContext _db;

        public BorrowRecordRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public IEnumerable<BorrowRecord> GetAll()
        {
            return _db.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.Borrower)
                .AsNoTracking()
                .ToList();
        }

        public BorrowRecord GetById(int id)
        {
            return _db.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.Borrower)
                .FirstOrDefault(r => r.Id == id);
        }

        public IEnumerable<Book> GetBorrowedBooks(int borrowerId)
        {
            return _db.BorrowRecords
                .Include(r => r.Book)
                .Where(r => r.BorrowerId == borrowerId && r.ReturnDate == null)
                .Select(r => r.Book)
                .ToList();
        }

        public IEnumerable<object> GetBorrowerHistory(int borrowerId)
        {
            return _db.BorrowRecords
                .Include(r => r.Book)
                .Where(r => r.BorrowerId == borrowerId)
                .Select(r => new
                {
                    r.Id,
                    BookTitle = r.Book.Title,
                    r.BorrowDate,
                    r.ReturnDate,
                    Status = r.ReturnDate == null ? "Not Returned" : "Returned"
                })
                .ToList();
        }

        public bool BorrowBook(int bookId, int borrowerId)
        {
            var isBorrowed = _db.BorrowRecords
                .Any(r => r.BookId == bookId && r.ReturnDate == null);
            if (isBorrowed)
                return false;

            var record = new BorrowRecord
            {
                BookId = bookId,
                BorrowerId = borrowerId,
                BorrowDate = DateTime.UtcNow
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

            record.ReturnDate = DateTime.UtcNow;
            _db.BorrowRecords.Update(record);
            return Save();
        }

        public void Add(BorrowRecord record)
        {
            _db.BorrowRecords.Add(record);
        }

        public void Delete(int id)
        {
            var record = _db.BorrowRecords.Find(id);
            if (record != null)
                _db.BorrowRecords.Remove(record);
        }

        public bool Save()
        {
            return _db.SaveChanges() > 0;
        }
    }
}
