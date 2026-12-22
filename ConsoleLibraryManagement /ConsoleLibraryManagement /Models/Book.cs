using System.Text.Json.Serialization;

namespace ConsoleLibraryManagement.Models;

public class Book
{
    public string Code { get; }
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }

    [JsonInclude]
    public bool IsBorrowed { get; private set; }

    [JsonConstructor]
    public Book(string code, string title, string author, int year)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);

        if (year <= 0 || year > DateTime.Now.Year)
            throw new ArgumentOutOfRangeException(nameof(year));

        Code = code.Trim();
        Title = title.Trim();
        Author = author.Trim();
        Year = year;
    }

    public OperationResult Borrow()
    {
        if (IsBorrowed)
            return OperationResult.Fail("Книга вже зайнята.");

        IsBorrowed = true;

        return OperationResult.Ok("Книгу успішно взято.");
    }

    public OperationResult Return()
    {
        if (!IsBorrowed)
            return OperationResult.Fail("Книга вже доступна.");

        IsBorrowed = false;

        return OperationResult.Ok("Книгу успішно повернуто.");
    }
}