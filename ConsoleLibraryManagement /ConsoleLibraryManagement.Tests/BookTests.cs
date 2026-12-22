using ConsoleLibraryManagement.Models;
using Xunit;

namespace ConsoleLibraryManagement.Tests;

public class BookTests
{
    private static Book CreateBook()
    {
        return new Book("001", "1984", "George Orwell", 1949);
    }

    [Fact]
    public void Borrow_WhenAvailable_ShouldSucceed()
    {
        var book = CreateBook();

        var result = book.Borrow();

        Assert.True(result.IsSuccess);
        Assert.True(book.IsBorrowed);
    }

    [Fact]
    public void Borrow_WhenAlreadyBorrowed_ShouldFail()
    {
        var book = CreateBook();
        book.Borrow();

        var result = book.Borrow();

        Assert.False(result.IsSuccess);
        Assert.True(book.IsBorrowed);
    }

    [Fact]
    public void Return_WhenBorrowed_ShouldSucceed()
    {
        var book = CreateBook();
        book.Borrow();

        var result = book.Return();

        Assert.True(result.IsSuccess);
        Assert.False(book.IsBorrowed);
    }

    [Fact]
    public void Return_WhenAlreadyAvailable_ShouldFail()
    {
        var book = CreateBook();

        var result = book.Return();

        Assert.False(result.IsSuccess);
        Assert.False(book.IsBorrowed);
    }
}