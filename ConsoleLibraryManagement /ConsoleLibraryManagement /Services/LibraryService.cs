using ConsoleLibraryManagement.Interfaces;
using ConsoleLibraryManagement.Models;

namespace ConsoleLibraryManagement.Services;

public class LibraryService : ILibraryService
{
    private readonly IBookRepository _repository;

    public LibraryService(IBookRepository repository)
    {
        _repository = repository;
    }

    public OperationResult AddBook(Book book)
    {
        return _repository.Update(books =>
        {
            if (!books.TryAdd(book.Code, book))
                return OperationResult.Fail("Такий код вже існує.");

            return OperationResult.Ok("Книгу додано.");
        });
    }

    public OperationResult RemoveBook(string code)
    {
        return _repository.Update(books =>
        {
            if (!books.Remove(code))
                return OperationResult.Fail("Книгу не знайдено.");

            return OperationResult.Ok("Книгу видалено.");
        });
    }

    public OperationResult BorrowBook(string code)
    {
        return _repository.Update(books =>
        {
            if (!books.TryGetValue(code, out var book))
                return OperationResult.Fail("Книгу не знайдено.");

            return book.Borrow();
        });
    }

    public OperationResult ReturnBook(string code)
    {
        return _repository.Update(books =>
        {
            if (!books.TryGetValue(code, out var book))
                return OperationResult.Fail("Книгу не знайдено.");

            return book.Return();
        });
    }

    public List<Book> SearchByTitle(string title)
    {
        return _repository.GetAll()
            .Values
            .Where(book => book.Title.Contains(
                title, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Book> SearchByAuthor(string author)
    {
        return _repository.GetAll()
            .Values
            .Where(book => book.Author.Contains(
                author, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Book> GetAllBooks()
    {
        return _repository.GetAll()
            .Values
            .ToList();
    }

    public List<Book> GetAvailableBooks()
    {
        return _repository.GetAll()
            .Values
            .Where(book => !book.IsBorrowed)
            .ToList();
    }
}