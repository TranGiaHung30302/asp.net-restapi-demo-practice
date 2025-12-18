using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestAPIDemo.Data;
using RestAPIDemo.Models;

namespace RestAPIDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //static private List<Book> books = new List<Book>
        //{
        //     new Book
        //     {
        //         Id = 1,
        //         Title = "Book1",
        //         Author="Author1",
        //         YearPublished = 2020
        //     },
        //     new Book
        //     {
        //         Id = 2,
        //         Title = "Book2",
        //         Author="Author2",
        //         YearPublished = 2023
        //     },
        //     new Book
        //     {
        //         Id = 3,
        //         Title = "Book3",
        //         Author="Author3",
        //         YearPublished = 2024
        //     },
        //     new Book
        //     {
        //         Id = 4,
        //         Title = "Book4",
        //         Author="Author4",
        //         YearPublished = 2025
        //     },
        //     new Book
        //     {
        //         Id = 5,
        //         Title = "Book5",
        //         Author="Author5",
        //         YearPublished = 2019
        //     }
        //};

        //[HttpGet]
        //public ActionResult<List<Book>> GetBooks()
        //{
        //    return Ok(books);
        //}

        //[HttpGet("{id}")]
        //public ActionResult<Book> GetBookById(int id)
        //{
        //    var book = books.FirstOrDefault(x => x.Id == id);

        //    if (book == null)
        //        return NotFound();
        //    return Ok(book);
        //}

        //[HttpPost]
        //public ActionResult<Book> AddBook(Book newBook)
        //{
        //    if (newBook == null)
        //        return BadRequest();

        //    books.Add(newBook);
        //    return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        //}

        //[HttpPut("{id}")]
        //public IActionResult UpdateBook(int id, Book updatedBook)
        //{
        //    var book = books.FirstOrDefault(x => x.Id == id);
        //    if (book == null)
        //        return NotFound();

        //    book.Id = updatedBook.Id;
        //    book.Title = updatedBook.Title;
        //    book.Author = updatedBook.Author;
        //    book.YearPublished = updatedBook.YearPublished;

        //    return NoContent();

        //}

        //[HttpDelete("{id}")]
        //public IActionResult DeleteBook(int id)
        //{
        //    var book = books.FirstOrDefault(x => x.Id == id);
        //    if (book == null)
        //        return NotFound();

        //    books.Remove(book);
        //    return NoContent();

        //}


        private readonly RestAPIContext _context;

        public BooksController(RestAPIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddBook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            book.Id = updatedBook.Id;
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();

        }

    }
}
