using Library_API.Models;
using System.Collections.Generic;

namespace Library_API.Repositories
{
    public interface IBorrowerRepository
    {
        IEnumerable<Borrower> GetAll();
        Borrower GetById(int id);
        IEnumerable<Book> GetBorrowedBooks(int borrowerId);
        IEnumerable<object> GetBorrowerHistory(int borrowerId);
        void Add(Borrower borrower);
        void Update(Borrower borrower);
        void Delete(int id);
        bool Save();
    }
}
