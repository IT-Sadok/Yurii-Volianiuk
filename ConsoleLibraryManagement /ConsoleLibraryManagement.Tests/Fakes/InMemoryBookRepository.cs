using ConsoleLibraryManagement.Interfaces;
using ConsoleLibraryManagement.Models;

namespace ConsoleLibraryManagement.Tests.Fakes;

public class InMemoryBookRepository : IBookRepository
{
    private readonly object _lock = new();

    private Dictionary<string, Book> _books = new();

    public Dictionary<string, Book> GetAll()
    {
        lock (_lock)
        {
            return CloneBooks(_books);
        }
    }

    public OperationResult Update(
        Func<Dictionary<string, Book>, OperationResult> operation)
    {
        lock (_lock)
        {
            var books = CloneBooks(_books);

            var result = operation(books);

            if (result.IsSuccess)
                _books = CloneBooks(books);

            return result;
        }
    }

    private static Dictionary<string, Book> CloneBooks(
        Dictionary<string, Book> books)
    {
        return books.ToDictionary(
            pair => pair.Key,
            pair => CloneBook(pair.Value));
    }

    private static Book CloneBook(Book source)
    {
        var book = new Book(
            source.Code,
            source.Title,
            source.Author,
            source.Year);

        if (source.IsBorrowed)
            book.Borrow();

        return book;
    }
}