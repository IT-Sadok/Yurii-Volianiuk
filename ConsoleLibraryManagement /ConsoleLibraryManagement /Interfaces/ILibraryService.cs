using ConsoleLibraryManagement.Models;
namespace ConsoleLibraryManagement.Interfaces;

public interface ILibraryService
{
    OperationResult AddBook(Book book);
    OperationResult RemoveBook(string code);
    OperationResult BorrowBook(string code);
    OperationResult ReturnBook(string code);

    List<Book> SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
    List<Book> GetAllBooks();
    List<Book> GetAvailableBooks();
}