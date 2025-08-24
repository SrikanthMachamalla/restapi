using BooksLibrary.Models;
using BooksLibrary.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BooksLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController()
        {
            _bookService = new BookService();
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            List<Book> books = _bookService.GetBooks();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book =  _bookService.GetBookById(id);
            return book switch
            {
                null => NotFound(),
                _ => Ok(book)
            };
        }

        [HttpPost]
        public IActionResult AddNewBook(Book book)
        {
            var newBook = _bookService.AddNewBook(book);
            return newBook != null ? Ok("New Book added Successfully") : NotFound("Addition Of Book failed");

        }

        [HttpPut]
        public IActionResult ModifyBookDetails(Book book)
        {
            var bookDetails = _bookService.ModifyBookDetails(book);
            return bookDetails != null ? Ok("Book Details updated Successfully") : NotFound("Updation Of Book failed");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            bool? isBookDeleted = _bookService.DeleteBook(id);
            return (bool)isBookDeleted ? Ok("Book deleted Successfully") : NotFound("Deletion Of Book failed");
        }
    }
}
