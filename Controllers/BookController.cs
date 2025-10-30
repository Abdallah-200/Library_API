using Library_API.Models;
using Library_API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Library_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _bookRepo;

        public BookController(IBookRepository bookRepo)
        {
            _bookRepo = bookRepo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetAll()
        {
            var books = _bookRepo.GetAll();
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public ActionResult GetById(int id)
        {
            var book = _bookRepo.GetById(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public ActionResult Add(Book book)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _bookRepo.Add(book);
            if (_bookRepo.Save())
                return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);

            return BadRequest("Failed to save book");
        }

        [HttpPut("{id}")]
        public ActionResult Edit(int id, Book book)
        {
            if (id != book.Id) return BadRequest("ID mismatch");

            _bookRepo.Update(book);
            if (_bookRepo.Save())
                return Ok(book);

            return BadRequest("Update failed");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _bookRepo.Delete(id);
            if (_bookRepo.Save())
                return Ok();

            return NotFound();
        }

        [HttpGet("available")]
        public ActionResult<IEnumerable<Book>> GetAvailableBooks()
        {
            var books = _bookRepo.GetAvailableBooks();
            return Ok(books);
        }

        [HttpGet("category/{categoryId}")]
        public ActionResult<IEnumerable<Book>> GetBooksByCategory(int categoryId)
        {
            var books = _bookRepo.GetBooksByCategory(categoryId);
            return Ok(books);
        }

        [HttpGet("author/{authorId}")]
        public ActionResult<IEnumerable<Book>> GetBooksByAuthor(int authorId)
        {
            var books = _bookRepo.GetBooksByAuthor(authorId);
            return Ok(books);
        }

        [HttpGet("search")]
        public ActionResult<IEnumerable<Book>> Search([FromQuery] string keyword)
        {
            var books = _bookRepo.Search(keyword);
            return Ok(books);
        }

        [HttpPost("borrow")]
        public ActionResult BorrowBook([FromQuery] int bookId, [FromQuery] int borrowerId)
        {
            var success = _bookRepo.BorrowBook(bookId, borrowerId);
            if (!success)
                return BadRequest("Book is already borrowed or invalid data");

            return Ok("Book borrowed successfully");
        }

        [HttpPost("return")]
        public ActionResult ReturnBook([FromQuery] int bookId, [FromQuery] int borrowerId)
        {
            var success = _bookRepo.ReturnBook(bookId, borrowerId);
            if (!success)
                return BadRequest("Book was not borrowed or invalid data");

            return Ok("Book returned successfully");
        }
    }
}
