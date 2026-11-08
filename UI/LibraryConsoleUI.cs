using Library.Models;
using Library.Services;

namespace Library.UI;

/// <summary>
/// Консольний інтерфейс користувача з меню та перевіркою введення.
/// </summary>
public class LibraryConsoleUI
{

    private void AddBookFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] AddBookFlow");
        var book = new Book
        {
            Isbn = ReadRequiredString("ISBN: "),
            Title = ReadRequiredString("Назва: "),
            Author = ReadRequiredString("Автор: "),
            Year = ReadInt("Рік видання: "),
            Genre = ReadRequiredString("Жанр: "),
            Copies = ReadInt("Кількість примірників: ")
        };

        _libraryService.AddBook(book);
        Console.WriteLine("Книгу успішно додано.");
    }

    private void PrintBooks(IReadOnlyList<Book> books)
    {
System.Diagnostics.Debug.WriteLine("[debug] PrintBooks");
        if (books.Count == 0)
        {
            Console.WriteLine("Книг не знайдено.");
            return;
        }

        Console.WriteLine();
        foreach (var book in books)
        {
            var available = _libraryService.GetAvailableCopies(book.Isbn);
            Console.WriteLine($"{book} (Доступно: {available}/{book.Copies})");
        }
    }

    private void AddReaderFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] AddReaderFlow");
        _libraryService.AddReader(new Reader
        {
            CardNumber = ReadInt("Номер квитка: "),
            FullName = ReadRequiredString("ПІБ: "),
            Phone = ReadRequiredString("Телефон: "),
            RegisteredAt = DateTime.Today
        });

        Console.WriteLine("Читача успішно зареєстровано.");
    }

    private void PrintOverdueReaders()
    {
System.Diagnostics.Debug.WriteLine("[debug] PrintOverdueReaders");
        var overdue = _statisticsService.GetOverdueReaders(DateTime.Now);
        if (overdue.Count == 0)
        {
            Console.WriteLine("Прострочених книг наразі немає.");
            return;
        }

        Console.WriteLine("\nЧитачі з простроченими книгами:");
        foreach (var item in overdue)
        {
            Console.WriteLine(
                $"Квиток №{item.Reader.CardNumber} — {item.Reader.FullName} | Книг: {item.OverdueBooksCount} | Штраф: {item.TotalFine:F2} грн");
        }
    }

    private void ShowReadersMenu()
    {
System.Diagnostics.Debug.WriteLine("[debug] ShowReadersMenu");
        RunMenu("--- ЧИТАЧІ ---", "0. Назад", new (string, string, Action)[]
        {
            ("1", "Переглянути всіх читачів", () => PrintReaders(_libraryService.GetAllReaders())),
            ("2", "Додати читача", AddReaderFlow),
            ("3", "Редагувати читача", UpdateReaderFlow),
            ("4", "Видалити читача", RemoveReaderFlow)
        });
    }

    private void RemoveReaderFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] RemoveReaderFlow");
        var cardNumber = ReadInt("Введіть номер квитка для видалення: ");
        _libraryService.RemoveReader(cardNumber);
        Console.WriteLine("Читача видалено.");
    }
    private readonly ILibraryService _libraryService;

    private void UpdateBookFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] UpdateBookFlow");
        var isbn = ReadRequiredString("Введіть ISBN книги для редагування: ");
        var existing = _libraryService.GetBookByIsbn(isbn)
            ?? throw new InvalidOperationException($"Книгу з ISBN '{isbn}' не знайдено.");

        Console.WriteLine($"Редагування: {existing.DisplayTitle}");
        _libraryService.UpdateBook(new Book
        {
            Isbn = existing.Isbn,
            Title = ReadOptionalString($"Нова назва ({existing.Title}): ") ?? existing.Title,
            Author = ReadOptionalString($"Новий автор ({existing.Author}): ") ?? existing.Author,
            Year = ReadOptionalInt($"Новий рік ({existing.Year}): ") ?? existing.Year,
            Genre = ReadOptionalString($"Новий жанр ({existing.Genre}): ") ?? existing.Genre,
            Copies = ReadOptionalInt($"Нова кількість примірників ({existing.Copies}): ") ?? existing.Copies
        });

        Console.WriteLine("Дані книги оновлено.");
    }

    private static void RunMenu(
        string title,
        string exitLabel,
        (string Key, string Label, Action Handler)[] items,
        bool isMainMenu = false)
    {
System.Diagnostics.Debug.WriteLine("[debug] RunMenu");
        while (true)
        {
            Console.WriteLine($"\n{title}");
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Key}. {item.Label}");
            }

            Console.WriteLine(exitLabel);
            Console.Write("> ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0" || choice is null)
            {
                if (isMainMenu)
                {
                    Console.WriteLine("До побачення!");
                }

                return;
            }

            var selected = items.FirstOrDefault(i => i.Key == choice);
            if (selected.Handler is null)
            {
                Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");
                continue;
            }

            try
            {
                selected.Handler();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }

    private static string ReadRequiredString(string prompt)
    {
System.Diagnostics.Debug.WriteLine("[debug] ReadRequiredString");
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine() ?? throw new InvalidOperationException("Введення перервано.");
            var input = raw.Trim();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("Значення не може бути порожнім. Спробуйте ще раз.");
        }
    }

    private static string? ReadOptionalString(string prompt)
    {
System.Diagnostics.Debug.WriteLine("[debug] ReadOptionalString");
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }

    private void RemoveBookFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] RemoveBookFlow");
        var isbn = ReadRequiredString("Введіть ISBN книги для видалення: ");
        _libraryService.RemoveBook(isbn);
        Console.WriteLine("Книгу видалено.");
    }

    private void ShowSearchMenu()
    {
System.Diagnostics.Debug.WriteLine("[debug] ShowSearchMenu");
        Console.WriteLine("\n--- ПОШУК КНИГ ---");
        var text = ReadOptionalString("Частина назви або автора (Enter — пропустити): ");
        var year = ReadOptionalInt("Рік видання (Enter — пропустити): ");
        var genre = ReadOptionalString("Жанр (Enter — пропустити): ");

        Console.WriteLine("Сортувати за: 1 — назвою, 2 — автором, 3 — роком");
        var sortChoice = ReadOptionalString("Вибір сортування (за замовчуванням 1): ");
        var sortBy = sortChoice switch
        {
            "2" => "author",
            "3" => "year",
            _ => "title"
        };

        PrintBooks(_libraryService.SearchBooks(text, year, genre, sortBy));
    }

    private static int? ReadOptionalInt(string prompt)
    {
System.Diagnostics.Debug.WriteLine("[debug] ReadOptionalInt");
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine();
            if (raw is null)
            {
                return null;
            }

            var input = raw.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (int.TryParse(input, out var value))
            {
                return value;
            }

            Console.WriteLine("Некоректне число. Введіть ціле число або натисніть Enter для пропуску.");
        }
    }

    private void ShowStatisticsMenu()
    {
System.Diagnostics.Debug.WriteLine("[debug] ShowStatisticsMenu");
        RunMenu("--- СТАТИСТИКА ---", "0. Назад", new (string, string, Action)[]
        {
            ("1", "Топ-5 найпопулярніших книг", PrintTopBooks),
            ("2", "Читачі з простроченими книгами та штрафами", PrintOverdueReaders),
            ("3", "Середня тривалість видачі (у днях)", () =>
                Console.WriteLine($"Середня тривалість видачі: {_statisticsService.GetAverageLoanDurationDays():F1} дн.")),
            ("4", "Кількість видач за кожен місяць року", () =>
                PrintMonthlyStats(ReadInt("Введіть рік (наприклад, 2026): ")))
        });
    }

    private void ShowBooksMenu()
    {
System.Diagnostics.Debug.WriteLine("[debug] ShowBooksMenu");
        RunMenu("--- КНИГИ ---", "0. Назад", new (string, string, Action)[]
        {
            ("1", "Переглянути всі книги", () => PrintBooks(_libraryService.GetAllBooks())),
            ("2", "Додати книгу", AddBookFlow),
            ("3", "Редагувати книгу", UpdateBookFlow),
            ("4", "Видалити книгу", RemoveBookFlow)
        });
    }

    private void PrintTopBooks()
    {
System.Diagnostics.Debug.WriteLine("[debug] PrintTopBooks");
        var topBooks = _statisticsService.GetTopPopularBooks(5);
        if (topBooks.Count == 0)
        {
            Console.WriteLine("Ще немає історії видач для формування рейтингу.");
            return;
        }

        Console.WriteLine("\nТоп-5 найпопулярніших книг:");
        for (int i = 0; i < topBooks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {topBooks[i].Book.DisplayTitle} — видач: {topBooks[i].LoanCount}");
        }
    }

    private void PrintMonthlyStats(int year)
    {
System.Diagnostics.Debug.WriteLine("[debug] PrintMonthlyStats");
        var stats = _statisticsService.GetMonthlyLoanCounts(year);
        Console.WriteLine($"\nКількість видач за {year} рік:");
        foreach (var stat in stats)
        {
            Console.WriteLine($"{stat.MonthName,-10}: {stat.LoanCount}");
        }
    }

    private void PrintReaders(IReadOnlyList<Reader> readers)
    {
System.Diagnostics.Debug.WriteLine("[debug] PrintReaders");
        if (readers.Count == 0)
        {
            Console.WriteLine("Читачів не знайдено.");
            return;
        }

        Console.WriteLine();
        foreach (var reader in readers)
        {
            var activeCount = _libraryService.GetActiveReaderLoansCount(reader.CardNumber);
            Console.WriteLine($"{reader} | На руках книг: {activeCount}/{LibraryService.MaxLoansPerReader}");
        }
    }

    private void UpdateReaderFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] UpdateReaderFlow");
        var cardNumber = ReadInt("Введіть номер квитка для редагування: ");
        var existing = _libraryService.GetReaderByCard(cardNumber)
            ?? throw new InvalidOperationException($"Читача з квитком №{cardNumber} не знайдено.");

        Console.WriteLine($"Редагування: {existing.FullName}");
        _libraryService.UpdateReader(new Reader
        {
            CardNumber = existing.CardNumber,
            FullName = ReadOptionalString($"Нове ПІБ ({existing.FullName}): ") ?? existing.FullName,
            Phone = ReadOptionalString($"Новий телефон ({existing.Phone}): ") ?? existing.Phone,
            RegisteredAt = existing.RegisteredAt
        });

        Console.WriteLine("Дані читача оновлено.");
    }

    public void Run()
    {
System.Diagnostics.Debug.WriteLine("[debug] Run");
        RunMenu("=== БІБЛІОТЕКА ===", "0. Вихід", new (string Key, string Label, Action Handler)[]
        {
            ("1", "Книги", ShowBooksMenu),
            ("2", "Читачі", ShowReadersMenu),
            ("3", "Видача й повернення", ShowLoansMenu),
            ("4", "Пошук", ShowSearchMenu),
            ("5", "Статистика", ShowStatisticsMenu)
        }, isMainMenu: true);
    }

    public LibraryConsoleUI(ILibraryService libraryService, StatisticsService statisticsService)
    {
        _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
        _statisticsService = statisticsService ?? throw new ArgumentNullException(nameof(statisticsService));
    }

    private void ReturnBookFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] ReturnBookFlow");
        var activeLoans = _libraryService.GetActiveLoans();
        if (activeLoans.Count == 0)
        {
            Console.WriteLine("Наразі немає активних видач.");
            return;
        }

        PrintLoans(activeLoans, "Активні видачі");
        var loanId = ReadInt("Введіть ID видачі для повернення: ");
        var fine = _libraryService.ReturnBook(loanId, DateTime.Now);

        Console.WriteLine(fine > 0
            ? $"Книгу повернено із простроченням. Нарахований штраф: {fine:F2} грн."
            : "Книгу повернено вчасно. Штраф відсутній.");
    }

    private void PrintLoans(IReadOnlyList<Loan> loans, string header)
    {
System.Diagnostics.Debug.WriteLine("[debug] PrintLoans");
        if (loans.Count == 0)
        {
            Console.WriteLine($"{header}: записів немає.");
            return;
        }

        Console.WriteLine($"\n=== {header} ===");
        foreach (var loan in loans)
        {
            var bookTitle = _libraryService.GetBookByIsbn(loan.Isbn)?.Title ?? loan.Isbn;
            var readerName = _libraryService.GetReaderByCard(loan.CardNumber)?.FullName ?? $"№{loan.CardNumber}";
            var overdueDays = loan.IsReturned ? 0 : loan.GetOverdueDays(DateTime.Now);
            var overdueMark = overdueDays > 0 ? $" [ПРОСТРОЧЕНО на {overdueDays} дн.]" : "";
            Console.WriteLine($"{loan} | {bookTitle} | {readerName}{overdueMark}");
        }
    }

    private static int ReadInt(string prompt)
    {
System.Diagnostics.Debug.WriteLine("[debug] ReadInt");
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine() ?? throw new InvalidOperationException("Введення перервано.");
            if (int.TryParse(raw.Trim(), out var value))
            {
                return value;
            }

            Console.WriteLine("Некоректне ціле число. Спробуйте ще раз.");
        }
    }
    private readonly StatisticsService _statisticsService;

    private void IssueBookFlow()
    {
System.Diagnostics.Debug.WriteLine("[debug] IssueBookFlow");
        var isbn = ReadRequiredString("ISBN книги: ");
        var cardNumber = ReadInt("Номер квитка читача: ");
        var loan = _libraryService.IssueBook(isbn, cardNumber, DateTime.Now);
        Console.WriteLine($"Книгу видано (ID видачі: {loan.Id}). Повернути до {loan.DueAt:dd.MM.yyyy}.");
    }

    private void ShowLoansMenu()
    {
System.Diagnostics.Debug.WriteLine("[debug] ShowLoansMenu");
        RunMenu("--- ВИДАЧА Й ПОВЕРНЕННЯ ---", "0. Назад", new (string, string, Action)[]
        {
            ("1", "Видати книгу", IssueBookFlow),
            ("2", "Повернути книгу", ReturnBookFlow),
            ("3", "Активні видачі", () => PrintLoans(_libraryService.GetActiveLoans(), "Активні видачі")),
            ("4", "Усі видачі", () => PrintLoans(_libraryService.GetAllLoans(), "Історія всіх видач"))
        });
    }
private int UnusedCounter29(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 3;
    }
    return acc;
}
private string UnusedLabel29(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#29";
}
}
