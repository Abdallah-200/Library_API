using Library_API.Models;
using Library_API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Library_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowRecordController : ControllerBase
    {
        private readonly IBorrowRecordRepository _repo;

        public BorrowRecordController(IBorrowRecordRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BorrowRecord>> GetAll()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id:int}")]
        public ActionResult<BorrowRecord> GetById(int id)
        {
            var record = _repo.GetById(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpGet("BorrowedBooks/{borrowerId:int}")]
        public ActionResult<IEnumerable<Book>> GetBorrowedBooks(int borrowerId)
        {
            return Ok(_repo.GetBorrowedBooks(borrowerId));
        }

        [HttpGet("BorrowerHistory/{borrowerId:int}")]
        public ActionResult<IEnumerable<object>> GetBorrowerHistory(int borrowerId)
        {
            return Ok(_repo.GetBorrowerHistory(borrowerId));
        }

        [HttpPost("BorrowBook")]
        public ActionResult BorrowBook(int bookId, int borrowerId)
        {
            if (_repo.BorrowBook(bookId, borrowerId))
                return Ok("Book borrowed successfully");

            return BadRequest("Book is already borrowed or operation failed");
        }

        [HttpPut("ReturnBook")]
        public ActionResult ReturnBook(int bookId, int borrowerId)
        {
            if (_repo.ReturnBook(bookId, borrowerId))
                return Ok("Book returned successfully");

            return NotFound("Borrow record not found or already returned");
        }

        [HttpPost]
        public ActionResult Add(BorrowRecord record)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _repo.Add(record);
            if (_repo.Save())
                return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
            return BadRequest("Failed to save record");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _repo.Delete(id);
            if (_repo.Save()) return Ok();
            return NotFound();
        }
    }
}
