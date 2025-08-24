using BooksLibrary.Models;
using System.Net;

namespace BooksLibrary.Services
{
    public class BookService : IBookService
    {
        private static List<Book>? books = [];
        public Book? AddNewBook(Book book)
        {
            books?.Add(book);
            return book;
        }

        public bool? DeleteBook(int id)
        {
            var bookToBeDeleted = books?.FirstOrDefault(item => item.BookId == id);
            return (bookToBeDeleted != null) ? books?.Remove(bookToBeDeleted) : false;
        }

        public Book? GetBookById(int id)
        {
            var book = books?.FirstOrDefault(item => item.BookId == id);
            return book ?? null;
        }

        public List<Book> GetBooks()
        {
            return books;
        }

        public Book? ModifyBookDetails(Book book)
        {
            var bookFound = books?.FirstOrDefault(item => item.BookId == book.BookId);
            if (bookFound != null)
            {
                bookFound.Book_Title = book.Book_Title;
                bookFound.Book_Author = book.Book_Author;              
                books?.Append(bookFound);
                return book;
            }
            else
            {
                return null;
            }
        }
    }
}
