using BookCatalogRestAPI.Interfaces;
using BookCatalogRestAPI.Models;
using BookCatalogRESTAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BookCatalogRestAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [HttpGet("get-all-books")]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            _logger.LogInformation("Getting all books");
            return Ok(_bookService.GetAllBooks());
        }

        [HttpGet("book/{id:int}")]
        public ActionResult<Book> GetBook(int id)
        {
            _logger.LogInformation("Getting book with id {Id}", id);
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                _logger.LogWarning("Book with id {Id} not found", id);
                return NotFound(new { Message = $"Book with id {id} not found" });
            }
            return Ok(book);
        }

        [HttpPost("add")]
        public ActionResult AddBook([FromBody] CreateBookDto createBookDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid book model");
                return BadRequest(ModelState);
            }

            // Map DTO to domain model
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                Year = createBookDto.Year
            };

            _bookService.AddBook(book);
            _logger.LogInformation("Added new book with id {Id}", book.Id);

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, new
            {
                Message = "Book added successfully",
                Book = book
            });
        }


        [HttpPut("update/{id:int}")]
        public ActionResult UpdateBook(int id, [FromBody] CreateBookDto createBookDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid book model");
                return BadRequest(ModelState);
            }

            var existingBook = _bookService.GetBookById(id);
            if (existingBook == null)
            {
                _logger.LogWarning("Book with id {Id} not found", id);
                return NotFound(new { Message = $"Book with id {id} not found" });
            }

            // Map DTO to domain model
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                Year = createBookDto.Year
            };

            // Overwrite ID from route param
            book.Id = id;

            _bookService.UpdateBook(id, book);
            _logger.LogInformation("Book with id {Id} updated successfully", id);

            return Ok(new
            {
                Message = "Book updated successfully",
                Book = book
            });
        }

        [HttpDelete("delete/{id:int}")]
        public ActionResult DeleteBook(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                _logger.LogWarning("Book with id {Id} not found", id);
                return NotFound(new { Message = $"Book with id {id} not found" });
            }

            _bookService.DeleteBook(id);
            _logger.LogInformation("Book with id {Id} deleted", id);

            return Ok(new
            {
                Message = "Book deleted successfully",
                DeletedBook = book
            });
        }
    }
}
