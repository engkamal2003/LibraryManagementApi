using LibraryManagementApi.Data;
using LibraryManagementApi.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace LibraryManagementApi.Controllers
{

    [Authorize]
    [RoutePrefix("api/loans")]
    public class LoansController : ApiController
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();

        // GET: api/loans
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            var loans = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .ToList();

            return Ok(loans);
        }

        // GET: api/loans/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var loan = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefault(l => l.Id == id);

            if (loan == null)
                return NotFound();

            return Ok(loan);
        }

        // POST: api/loans
        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Loan loan)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = _context.Books.Find(loan.BookId);
            var member = _context.Members.Find(loan.MemberId);

            if (book == null)
                return BadRequest("Invalid BookId");

            if (member == null)
                return BadRequest("Invalid MemberId");

            if (book.AvailableCopies <= 0)
                return BadRequest("No available copies");

            loan.LoanDate = DateTime.Now;
            loan.Status = "Borrowed";

            book.AvailableCopies -= 1;

            _context.Loans.Add(loan);
            _context.SaveChanges();

            return Content(HttpStatusCode.Created, loan);
        }

        // PUT: api/loans/return/5
        [HttpPut]
        [Route("return/{id:int}")]
        public IHttpActionResult ReturnBook(int id)
        {
            var loan = _context.Loans.Find(id);

            if (loan == null)
                return NotFound();

            if (loan.Status == "Returned")
                return BadRequest("Already returned");

            var book = _context.Books.Find(loan.BookId);
            if (book != null)
                book.AvailableCopies += 1;

            loan.ReturnDate = DateTime.Now;
            loan.Status = "Returned";

            _context.SaveChanges();

            return Ok("Book returned successfully");
        }

        // DELETE: api/loans/5
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var loan = _context.Loans.Find(id);

            if (loan == null)
                return NotFound();

            _context.Loans.Remove(loan);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}