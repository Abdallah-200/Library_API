using Library_API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Library_API.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _db;

        public AuthorRepository(LibraryDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Author> GetAll()
        {
            return _db.Authors.AsNoTracking().ToList();
        }

        public Author GetById(int id)
        {
            return _db.Authors.FirstOrDefault(a => a.Id == id);
        }

        public IEnumerable<Author> SearchAuthors(string name)
        {
            return _db.Authors
                .Where(a => a.Name.Contains(name))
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

        public void Add(Author author)
        {
            _db.Authors.Add(author);
        }

        public void Update(Author author)
        {
            _db.Authors.Update(author);
        }

        public void Delete(int id)
        {
            var author = _db.Authors.Find(id);
            if (author != null)
                _db.Authors.Remove(author);
        }

        public bool Save()
        {
            return _db.SaveChanges() > 0;
        }
    }
}
