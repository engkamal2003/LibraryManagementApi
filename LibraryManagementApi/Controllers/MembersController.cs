using LibraryManagementApi.Data;
using LibraryManagementApi.Models;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace LibraryManagementApi.Controllers
{

    [Authorize]
    [RoutePrefix("api/members")]
    public class MembersController : ApiController
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_context.Members.ToList());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
                return NotFound();

            return Ok(member);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Member member)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Members.Add(member);
            _context.SaveChanges();

            return Content(HttpStatusCode.Created, member);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
                return NotFound();

            _context.Members.Remove(member);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}