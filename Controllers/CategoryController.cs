using Library_API.Models;
using Library_API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Library_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repo;

        public CategoryController(ICategoryRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetAll()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id:int}")]
        public ActionResult<Category> GetById(int id)
        {
            var category = _repo.GetById(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        [HttpGet("Search")]
        public ActionResult<IEnumerable<Category>> Search(string name)
        {
            return Ok(_repo.Search(name));
        }

        [HttpGet("{categoryId}/Books")]
        public ActionResult<IEnumerable<Book>> GetBooksByCategory(int categoryId)
        {
            return Ok(_repo.GetBooksByCategory(categoryId));
        }

        [HttpGet("TopCategories")]
        public ActionResult<IEnumerable<object>> GetTopCategories()
        {
            return Ok(_repo.GetTopCategories());
        }

        [HttpPost]
        public ActionResult Add(Category category)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _repo.Add(category);
            if (_repo.Save())
                return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
            return BadRequest("Failed to save category");
        }

        [HttpPut("{id}")]
        public ActionResult Edit(int id, Category category)
        {
            if (id != category.Id) return BadRequest("ID mismatch");
            _repo.Update(category);
            if (_repo.Save())
                return Ok(category);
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
