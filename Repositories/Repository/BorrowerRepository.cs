using Library_API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Library_API.Repositories
{
    public class BorrowerRepository : IBorrowerRepository
    {
        private readonly LibraryDbContext _db;

        public BorrowerRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Borrower> GetAll()
        {
            return _db.Borrowers.AsNoTracking().ToList();
        }

        public Borrower GetById(int id)
        {
            return _db.Borrowers.FirstOrDefault(b => b.Id == id);
        }


        public IEnumerable<Book> GetBorrowedBooks(int borrowerId)
        {
            return _db.BorrowRecords
                .Include(br => br.Book)
                .Where(br => br.BorrowerId == borrowerId && br.ReturnDate == null)
                .Select(br => br.Book)
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<object> GetBorrowerHistory(int borrowerId)
        {
            return _db.BorrowRecords
                .Include(br => br.Book)
                .Where(br => br.BorrowerId == borrowerId)
                .Select(br => new
                {
                    BookTitle = br.Book.Title,
                    BorrowDate = br.BorrowDate,
                    ReturnDate = br.ReturnDate
                })
                .OrderByDescending(x => x.BorrowDate)
                .ToList();
        }

        public void Add(Borrower borrower)
        {
            _db.Borrowers.Add(borrower);
        }

        public void Update(Borrower borrower)
        {
            _db.Borrowers.Update(borrower);
        }

        public void Delete(int id)
        {
            var borrower = _db.Borrowers.Find(id);
            if (borrower != null)
                _db.Borrowers.Remove(borrower);
        }

        public bool Save()
        {
            return _db.SaveChanges() > 0;
        }
    }
}
