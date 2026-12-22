using ConsoleLibraryManagement.Models;
using ConsoleLibraryManagement.Services;
using ConsoleLibraryManagement.Tests.Fakes;

namespace ConsoleLibraryManagement.Tests;

public class LibraryServiceTests
{
    private readonly InMemoryBookRepository _repository;
    private readonly LibraryService _service;

    public LibraryServiceTests()
    {
        _repository = new InMemoryBookRepository();
        _service = new LibraryService(_repository);
    }

    private void AddTestBook()
    {
        var result = _service.AddBook(
            new Book("001", "1984", "George Orwell", 1949));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void BorrowBook_WhenAvailable_ShouldSucceed()
    {
        AddTestBook();

        var result = _service.BorrowBook("001");

        Assert.True(result.IsSuccess);
        Assert.True(_repository.GetAll()["001"].IsBorrowed);
    }

    [Fact]
    public void BorrowBook_WhenAlreadyBorrowed_ShouldFail()
    {
        AddTestBook();
        _service.BorrowBook("001");

        var result = _service.BorrowBook("001");

        Assert.False(result.IsSuccess);
        Assert.True(_repository.GetAll()["001"].IsBorrowed);
    }

    [Fact]
    public void BorrowBook_WhenNotFound_ShouldFail()
    {
        var result = _service.BorrowBook("999");

        Assert.False(result.IsSuccess);
        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void ReturnBook_WhenBorrowed_ShouldSucceed()
    {
        AddTestBook();
        _service.BorrowBook("001");

        var result = _service.ReturnBook("001");

        Assert.True(result.IsSuccess);
        Assert.False(_repository.GetAll()["001"].IsBorrowed);
    }

    [Fact]
    public void ReturnBook_WhenAlreadyAvailable_ShouldFail()
    {
        AddTestBook();

        var result = _service.ReturnBook("001");

        Assert.False(result.IsSuccess);
        Assert.False(_repository.GetAll()["001"].IsBorrowed);
    }

    [Fact]
    public void ReturnBook_WhenNotFound_ShouldFail()
    {
        var result = _service.ReturnBook("999");

        Assert.False(result.IsSuccess);
        Assert.Empty(_repository.GetAll());
    }
}