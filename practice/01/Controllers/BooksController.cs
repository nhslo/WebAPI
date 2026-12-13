using Microsoft.AspNetCore.Mvc;
using WebApiPrac1.Models;

namespace WebApiPrac1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private static readonly List<Book> Books = new()
    {
        new Book { Id = 1, Title = "Clean Code", Author = "Robert Martin", Year = 2008, Genre = "Programming", Pages = 464 },
        new Book { Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Year = 1937, Genre = "Fantasy", Pages = 310 }
    };

    [HttpGet]
    public ActionResult<List<Book>> GetAll() => Ok(Books);

    [HttpGet("{id:int}")]
    public ActionResult<Book> GetById(int id)
    {
        var book = Books.FirstOrDefault(item => item.Id == id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public ActionResult<Book> Create(Book book)
    {
        book.Id = Books.Count == 0 ? 1 : Books.Max(item => item.Id) + 1;
        Books.Add(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }
}
