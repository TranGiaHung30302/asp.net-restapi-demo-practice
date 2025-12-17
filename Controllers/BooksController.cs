using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RestAPIDemo.Models;

namespace RestAPIDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book>
        {
             new Book
             {
                 Id = 1,
                 Title = "Book1",
                 Author="Author1",
                 YearPublished = 2020
             },
             new Book
             {
                 Id = 2,
                 Title = "Book2",
                 Author="Author2",
                 YearPublished = 2023
             },
             new Book
             {
                 Id = 3,
                 Title = "Book3",
                 Author="Author3",
                 YearPublished = 2024
             },
             new Book
             {
                 Id = 4,
                 Title = "Book4",
                 Author="Author4",
                 YearPublished = 2025
             },
             new Book
             {
                 Id = 5,
                 Title = "Book5",
                 Author="Author5",
                 YearPublished = 2019
             }
        };

        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            books.Add(newBook);
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();

            book.Id = updatedBook.Id;
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;

            return NoContent();

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();

            books.Remove(book);
            return NoContent();

        }

    }
}
