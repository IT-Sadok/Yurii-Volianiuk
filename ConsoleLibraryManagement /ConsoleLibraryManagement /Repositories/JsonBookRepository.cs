using System.Text.Json;
using ConsoleLibraryManagement.Interfaces;
using ConsoleLibraryManagement.Models;
using System.Collections.Concurrent;

namespace ConsoleLibraryManagement.Repositories;

public class JsonBookRepository : IBookRepository
{
    private static readonly ConcurrentDictionary<string, object>
        FileLocks = new(
            OperatingSystem.IsWindows()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal);

    private readonly object _lock;
    private readonly string _filePath;

    public JsonBookRepository(string filePath)
    {
        _filePath = Path.GetFullPath(filePath);

        _lock = FileLocks.GetOrAdd(
            _filePath,
            _ => new object());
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