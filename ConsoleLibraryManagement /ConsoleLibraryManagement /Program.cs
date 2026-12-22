using ConsoleLibraryManagement.Models;
using ConsoleLibraryManagement.Interfaces;
using ConsoleLibraryManagement.Repositories;
using ConsoleLibraryManagement.Services;

IBookRepository repository =
    new JsonBookRepository("books.json");

ILibraryService library =
    new LibraryService(repository);

while (true)
{
    Console.WriteLine("\n========== БІБЛІОТЕКА 📚 ==========");
    Console.WriteLine("1. Додати книгу");
    Console.WriteLine("2. Видалити книгу");
    Console.WriteLine("3. Пошук за назвою");
    Console.WriteLine("4. Пошук за автором");
    Console.WriteLine("5. Показати всі книги");
    Console.WriteLine("6. Взяти книгу");
    Console.WriteLine("7. Повернути книгу");
    Console.WriteLine("8. Показати доступні книги");
    Console.WriteLine("0. Вихід");
    Console.WriteLine("===================================");

    Console.Write("Оберіть дію: ");
    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                AddBook();
                break;

            case "2":
                DisplayResult(library.RemoveBook(ReadCode()));
                break;

            case "3":
                Console.Write("Введіть назву: ");
                string title = Console.ReadLine() ?? "";

                DisplayBooks(library.SearchByTitle(title));
                break;

            case "4":
                Console.Write("Введіть автора: ");
                string author = Console.ReadLine() ?? "";

                DisplayBooks(library.SearchByAuthor(author));
                break;

            case "5":
                DisplayBooks(library.GetAllBooks());
                break;

            case "6":
                DisplayResult(library.BorrowBook(ReadCode()));
                break;

            case "7":
                DisplayResult(library.ReturnBook(ReadCode()));
                break;

            case "8":
                DisplayBooks(library.GetAvailableBooks());
                break;

            case "0":
            case null:
                Console.WriteLine("До побачення!");
                return;

            default:
                Console.WriteLine("Невідома команда!");
                break;
        }
    }
    catch (ArgumentException ex)
    {
        DisplayResult(OperationResult.Fail(ex.Message));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void AddBook()
{
    Console.Write("Назва: ");
    string title = Console.ReadLine() ?? "";

    Console.Write("Автор: ");
    string author = Console.ReadLine() ?? "";

    Console.Write("Рік випуску: ");

    if (!int.TryParse(Console.ReadLine(), out int year))
    {
        DisplayResult(OperationResult.Fail("Некоректний рік!"));
        return;
    }

    string code = ReadCode();

    var book = new Book(code, title, author, year);

    DisplayResult(library.AddBook(book));
}

static string ReadCode()
{
    Console.Write("Код книги: ");
    return Console.ReadLine()?.Trim() ?? "";
}

static void DisplayResult(OperationResult result)
{
    Console.ForegroundColor = result.IsSuccess
        ? ConsoleColor.Green
        : ConsoleColor.Red;

    Console.WriteLine(result.Message);

    Console.ResetColor();
}

static void DisplayBooks(List<Book> books)
{
    if (books.Count == 0)
    {
        Console.WriteLine("Книг не знайдено.");
        return;
    }

    Console.WriteLine("\n========== СПИСОК КНИГ ==========");

    foreach (var book in books)
    {
        Console.WriteLine($"Код: {book.Code}");
        Console.WriteLine($"Назва: {book.Title}");
        Console.WriteLine($"Автор: {book.Author}");
        Console.WriteLine($"Рік: {book.Year}");

        Console.ForegroundColor = book.IsBorrowed
            ? ConsoleColor.Red
            : ConsoleColor.Green;

        Console.WriteLine(
            $"Статус: {(book.IsBorrowed ? "Зайнята" : "Доступна")}"
        );

        Console.ResetColor();
        Console.WriteLine("--------------------------------");
    }
}