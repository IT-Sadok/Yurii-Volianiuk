using System.Text.Json;
using ConsoleLibraryManagement.Interfaces;
using ConsoleLibraryManagement.Models;

namespace ConsoleLibraryManagement.Repositories;

public class JsonBookRepository : IBookRepository
{
private static readonly object _lock = new();
private readonly string _filePath;

public JsonBookRepository(string filePath)
{
    _filePath = filePath;
}

public Dictionary<string, Book> GetAll()
{
    lock (_lock)
    {
        return Load();
    }
}

public OperationResult Update(
    Func<Dictionary<string, Book>, OperationResult> operation)
{
    lock (_lock)
    {
        var books = Load();

        var result = operation(books);

        if (result.IsSuccess)
            Save(books);

        return result;
    }
}

private Dictionary<string, Book> Load()
{
    if (!File.Exists(_filePath))
        return new Dictionary<string, Book>();

    var json = File.ReadAllText(_filePath);

    return JsonSerializer
               .Deserialize<Dictionary<string, Book>>(json)
           ?? new Dictionary<string, Book>();
}

private void Save(Dictionary<string, Book> books)
{
    var json = JsonSerializer.Serialize(
        books,
        new JsonSerializerOptions { WriteIndented = true });

    File.WriteAllText(_filePath, json);
}
}