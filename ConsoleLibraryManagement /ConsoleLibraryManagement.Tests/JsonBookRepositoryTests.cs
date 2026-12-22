using ConsoleLibraryManagement.Models;
using ConsoleLibraryManagement.Repositories;
using ConsoleLibraryManagement.Services;

namespace ConsoleLibraryManagement.Tests;

public class JsonBookRepositoryTests : IDisposable
{
    private readonly string _filePath;
    private readonly JsonBookRepository _repository;
    private readonly LibraryService _service;

    public JsonBookRepositoryTests()
    {
        _filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.json");

        _repository = new JsonBookRepository(_filePath);
        _service = new LibraryService(_repository);
    }

    [Fact]
    public async Task AddBook_Concurrently_ShouldNotLoseUpdates()
    {
        const int bookCount = 100;

        var tasks = Enumerable.Range(1, bookCount)
            .Select(i => Task.Run(() =>
                _service.AddBook(
                    new Book(
                        i.ToString(),
                        $"Book {i}",
                        "Author",
                        2020))))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.All(results, result =>
            Assert.True(result.IsSuccess));

        Assert.Equal(bookCount, _repository.GetAll().Count);
    }

    [Fact]
    public async Task BorrowBook_Concurrently_OnlyOneShouldSucceed()
    {
        _service.AddBook(
            new Book("001", "1984", "George Orwell", 1949));

        var tasks = Enumerable.Range(0, 20)
            .Select(_ => Task.Run(() =>
                _service.BorrowBook("001")))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Single(results.Where(r => r.IsSuccess));

        Assert.Equal(19, results.Count(r => !r.IsSuccess));

        Assert.True(_repository.GetAll()["001"].IsBorrowed);
    }

    [Fact]
    public async Task ReturnBook_Concurrently_OnlyOneShouldSucceed()
    {
        _service.AddBook(
            new Book("001", "1984", "George Orwell", 1949));

        _service.BorrowBook("001");

        var tasks = Enumerable.Range(0, 20)
            .Select(_ => Task.Run(() =>
                _service.ReturnBook("001")))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Single(results.Where(r => r.IsSuccess));

        Assert.Equal(19, results.Count(r => !r.IsSuccess));

        Assert.False(_repository.GetAll()["001"].IsBorrowed);
    }

    public void Dispose()
    {
        if (File.Exists(_filePath))
            File.Delete(_filePath);
    }
}