using ConsoleLibraryManagement.Models;
namespace ConsoleLibraryManagement.Interfaces;

public interface IBookRepository
{
    Dictionary<string, Book> GetAll();

    OperationResult Update(
        Func<Dictionary<string, Book>, OperationResult> operation);
}