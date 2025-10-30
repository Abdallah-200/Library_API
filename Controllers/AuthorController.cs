using Library_API.Models;
using Library_API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Library_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _repo;

        public AuthorController(IAuthorRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Author>> GetAll()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id:int}")]
        public ActionResult<Author> GetById(int id)
        {
            var author = _repo.GetById(id);
            if (author == null) return NotFound();
            return Ok(author);
        }

        [HttpGet("Search")]
        public ActionResult<IEnumerable<Author>> SearchAuthors(string name)
        {
            return Ok(_repo.SearchAuthors(name));
        }

        [HttpGet("{authorId}/Books")]
        public ActionResult<IEnumerable<Book>> GetBooksByAuthor(int authorId)
        {
            return Ok(_repo.GetBooksByAuthor(authorId));
        }

        [HttpPost]
        public ActionResult Add(Author author)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _repo.Add(author);
            if (_repo.Save())
                return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
            return BadRequest("Failed to save author");
        }

        [HttpPut("{id}")]
        public ActionResult Edit(int id, Author author)
        {
            if (id != author.Id) return BadRequest("ID mismatch");
            _repo.Update(author);
            if (_repo.Save())
                return Ok(author);
            return BadRequest("Update failed");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _repo.Delete(id);
            if (_repo.Save())
                return Ok();
            return NotFound();
        }
    }
}
