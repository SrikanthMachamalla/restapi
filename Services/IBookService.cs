using BooksLibrary.Models;

namespace BooksLibrary.Services
{
    public interface IBookService
    {
        List<Book> GetBooks();
        Book GetBookById(int id);
        Book AddNewBook(Book book);
        Book ModifyBookDetails(Book book);
        bool? DeleteBook(int id);
    }
}
