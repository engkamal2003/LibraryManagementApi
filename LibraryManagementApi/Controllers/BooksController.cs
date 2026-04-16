using LibraryManagementApi.Data;
using LibraryManagementApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;

[Authorize]
[RoutePrefix("api/books")]
public class BooksController : ApiController
{
    private readonly LibraryDbContext _context = new LibraryDbContext();

    [HttpGet]
    [Route("")]
    public IHttpActionResult GetAll()
    {
        var books = _context.Books.ToList();
        return Ok(books);
    }

    [HttpGet]
    [Route("{id:int}")]
    public IHttpActionResult GetById(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpPost]
    [Route("")]
    public IHttpActionResult Create(Book book)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _context.Books.Add(book);
        _context.SaveChanges();

        return Content(HttpStatusCode.Created, book);
    }

    [HttpPut]
    [Route("{id:int}")]
    public IHttpActionResult Update(int id, Book updatedBook)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var book = _context.Books.Find(id);
        if (book == null)
            return NotFound();

        book.Title = updatedBook.Title;
        book.Author = updatedBook.Author;
        book.ISBN = updatedBook.ISBN;
        book.PublishedYear = updatedBook.PublishedYear;
        book.TotalCopies = updatedBook.TotalCopies;
        book.AvailableCopies = updatedBook.AvailableCopies;
        book.Category = updatedBook.Category;

        _context.SaveChanges();
        return Ok(book);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete]
    [Route("{id:int}")]
    public IHttpActionResult Delete(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null)
            return NotFound();

        _context.Books.Remove(book);
        _context.SaveChanges();

        return Ok("Book deleted successfully.");
    }
}
