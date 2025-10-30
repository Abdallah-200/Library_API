using Library_API.Models;
using Library_API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Library_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowerController : ControllerBase
    {
        private readonly IBorrowerRepository _borrowerRepo;

        public BorrowerController(IBorrowerRepository borrowerRepo)
        {
            _borrowerRepo = borrowerRepo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Borrower>> GetAll()
        {
            var borrowers = _borrowerRepo.GetAll();
            return Ok(borrowers);
        }

        [HttpGet("{id:int}")]
        public ActionResult GetById(int id)
        {
            var borrower = _borrowerRepo.GetById(id);
            if (borrower == null) return NotFound();
            return Ok(borrower);
        }

       
      

        [HttpPost]
        public ActionResult Add(Borrower borrower)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _borrowerRepo.Add(borrower);
            if (_borrowerRepo.Save())
                return CreatedAtAction(nameof(GetById), new { id = borrower.Id }, borrower);

            return BadRequest("Failed to add borrower");
        }

        [HttpPut("{id}")]
        public ActionResult Edit(int id, Borrower borrower)
        {
            if (id != borrower.Id) return BadRequest("ID mismatch");

            _borrowerRepo.Update(borrower);
            if (_borrowerRepo.Save())
                return Ok(borrower);

            return BadRequest("Update failed");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _borrowerRepo.Delete(id);
            if (_borrowerRepo.Save())
                return Ok();

            return NotFound();
        }
    }
}
