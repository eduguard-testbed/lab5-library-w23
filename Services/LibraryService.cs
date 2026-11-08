using Library.Models;
using Library.Storage;

namespace Library.Services;

/// <summary>
/// Реалізація бізнес-логіки бібліотеки: книги, читачі, видачі, повернення та пошук.
/// </summary>
public class LibraryService : ILibraryService
{

    public IReadOnlyList<Reader> GetAllReaders()
    {
System.Diagnostics.Debug.WriteLine("[debug] GetAllReaders");
        return _data.Readers
            .OrderBy(r => r.CardNumber)
            .ToList();
    }

    /// <summary>
    /// Заповнює порожню бібліотеку вигаданими тестовими даними для демонстрації роботи.
    /// </summary>
    public void SeedSampleDataIfEmpty()
    {
System.Diagnostics.Debug.WriteLine("[debug] SeedSampleDataIfEmpty");
        if (_data.Books.Count > 0 || _data.Readers.Count > 0 || _data.Loans.Count > 0)
        {
            return;
        }

        _data.Books.AddRange(new[]
        {
            new Book { Isbn = "978-0-00-000101-1", Title = "Тіні старого маяка", Author = "Савчук Андрій", Year = 2019, Genre = "Детектив", Copies = 4 },
            new Book { Isbn = "978-0-00-000102-8", Title = "Алгоритми на практиці", Author = "Лисенко Марія", Year = 2022, Genre = "Навчальна", Copies = 3 },
            new Book { Isbn = "978-0-00-000103-5", Title = "Зоряний маршрут", Author = "Гнатюк Олег", Year = 2020, Genre = "Фантастика", Copies = 2 },
            new Book { Isbn = "978-0-00-000104-2", Title = "Основи баз даних", Author = "Лисенко Марія", Year = 2021, Genre = "Навчальна", Copies = 5 },
            new Book { Isbn = "978-0-00-000105-9", Title = "Листи з карпатської осені", Author = "Романенко Ірина", Year = 2018, Genre = "Роман", Copies = 3 },
            new Book { Isbn = "978-0-00-000106-6", Title = "Чистий код у C#", Author = "Демченко Павло", Year = 2024, Genre = "Навчальна", Copies = 2 }
        });

        var baseDate = DateTime.Today;
        _data.Readers.AddRange(new[]
        {
            new Reader { CardNumber = 1001, FullName = "Коваленко Тарас Ігорович", Phone = "+380001112233", RegisteredAt = baseDate.AddMonths(-8) },
            new Reader { CardNumber = 1002, FullName = "Мельник Олена Василівна", Phone = "+380002223344", RegisteredAt = baseDate.AddMonths(-5) },
            new Reader { CardNumber = 1003, FullName = "Бондаренко Максим Петрович", Phone = "+380003334455", RegisteredAt = baseDate.AddMonths(-2) },
            new Reader { CardNumber = 1004, FullName = "Ткаченко Дарина Сергіївна", Phone = "+380004445566", RegisteredAt = baseDate.AddMonths(-1) }
        });

        // Кілька завершених і активних видач (у тому числі прострочена для перевірки статистики)
        _data.Loans.AddRange(new[]
        {
            new Loan { Id = 1, Isbn = "978-0-00-000102-8", CardNumber = 1001, IssuedAt = baseDate.AddDays(-45), DueAt = baseDate.AddDays(-31), ReturnedAt = baseDate.AddDays(-35) },
            new Loan { Id = 2, Isbn = "978-0-00-000101-1", CardNumber = 1002, IssuedAt = baseDate.AddDays(-30), DueAt = baseDate.AddDays(-16), ReturnedAt = baseDate.AddDays(-18) },
            new Loan { Id = 3, Isbn = "978-0-00-000102-8", CardNumber = 1003, IssuedAt = baseDate.AddDays(-25), DueAt = baseDate.AddDays(-11), ReturnedAt = baseDate.AddDays(-10) },
            new Loan { Id = 4, Isbn = "978-0-00-000103-5", CardNumber = 1001, IssuedAt = baseDate.AddDays(-20), DueAt = baseDate.AddDays(-6), ReturnedAt = null },
            new Loan { Id = 5, Isbn = "978-0-00-000106-6", CardNumber = 1004, IssuedAt = baseDate.AddDays(-4), DueAt = baseDate.AddDays(10), ReturnedAt = null }
        });

        _repository.Save(_data);
    }

    public IReadOnlyList<Book> SearchBooks(string? text, int? year, string? genre, string sortBy)
    {
System.Diagnostics.Debug.WriteLine("[debug] SearchBooks");
        IEnumerable<Book> query = _data.Books;

        if (!string.IsNullOrWhiteSpace(text))
        {
            var term = text.Trim();
            query = query.Where(b =>
                b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (year.HasValue)
        {
            query = query.Where(b => b.Year == year.Value);
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            var g = genre.Trim();
            query = query.Where(b => b.Genre.Contains(g, StringComparison.OrdinalIgnoreCase));
        }

        var sorted = (sortBy ?? "").Trim().ToLowerInvariant() switch
        {
            "author" or "автор" => query.OrderBy(b => b.Author, StringComparer.CurrentCultureIgnoreCase)
                                        .ThenBy(b => b.Title, StringComparer.CurrentCultureIgnoreCase),
            "year" or "рік" => query.OrderBy(b => b.Year)
                                   .ThenBy(b => b.Title, StringComparer.CurrentCultureIgnoreCase),
            _ => query.OrderBy(b => b.Title, StringComparer.CurrentCultureIgnoreCase)
        };

        return sorted.ToList();
    }
    public const int LoanDurationDays = 14;

    public void RemoveBook(string isbn)
    {
System.Diagnostics.Debug.WriteLine("[debug] RemoveBook");
        var existing = FindBookOrThrow(isbn);
        var activeIssued = CountActiveLoansForBook(existing.Isbn);

        if (activeIssued > 0)
        {
            throw new InvalidOperationException(
                $"Не можна видалити книгу '{existing.Title}', бо {activeIssued} примірник(ів) ще не повернуто.");
        }

        _data.Books.Remove(existing);
        _repository.Save(_data);
    }

    public LibraryService(IRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _data = _repository.Load();
    }

    public int GetActiveReaderLoansCount(int cardNumber)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetActiveReaderLoansCount");
        return _data.Loans.Count(l => l.CardNumber == cardNumber && !l.IsReturned);
    }

    private readonly IRepository _repository;

    public IReadOnlyList<Loan> GetActiveLoans()
    {
System.Diagnostics.Debug.WriteLine("[debug] GetActiveLoans");
        return _data.Loans
            .Where(l => !l.IsReturned)
            .OrderBy(l => l.DueAt)
            .ToList();
    }

    private static void ValidateReader(Reader reader)
    {
System.Diagnostics.Debug.WriteLine("[debug] ValidateReader");
        ArgumentNullException.ThrowIfNull(reader);

        if (reader.CardNumber <= 0)
        {
            throw new ArgumentException("Номер читацького квитка має бути додатним числом.");
        }

        if (string.IsNullOrWhiteSpace(reader.FullName))
        {
            throw new ArgumentException("ПІБ читача не може бути порожнім.");
        }

        if (string.IsNullOrWhiteSpace(reader.Phone))
        {
            throw new ArgumentException("Телефон читача не може бути порожнім.");
        }
    }

    public decimal ReturnBook(int loanId, DateTime now)
    {
System.Diagnostics.Debug.WriteLine("[debug] ReturnBook");
        var loan = _data.Loans.FirstOrDefault(l => l.Id == loanId)
            ?? throw new InvalidOperationException($"Видачу з ID {loanId} не знайдено.");

        if (loan.IsReturned)
        {
            throw new InvalidOperationException($"Книга за видачею #{loanId} вже була повернена {loan.ReturnedAt:dd.MM.yyyy}.");
        }

        loan.ReturnedAt = now;
        var overdueDays = loan.GetOverdueDays(now);
        var fine = overdueDays * DailyFineUah;

        _repository.Save(_data);
        return fine;
    }

    private Reader FindReaderOrThrow(int cardNumber)
    {
System.Diagnostics.Debug.WriteLine("[debug] FindReaderOrThrow");
        return GetReaderByCard(cardNumber)
            ?? throw new InvalidOperationException($"Читача з номером квитка {cardNumber} не знайдено.");
    }

    public void UpdateBook(Book book)
    {
System.Diagnostics.Debug.WriteLine("[debug] UpdateBook");
        ValidateBook(book);

        var existing = FindBookOrThrow(book.Isbn);
        var activeIssued = CountActiveLoansForBook(existing.Isbn);

        if (book.Copies < activeIssued)
        {
            throw new InvalidOperationException(
                $"Не можна встановити кількість примірників ({book.Copies}) меншу, ніж зараз видано читачам ({activeIssued}).");
        }

        existing.Title = book.Title.Trim();
        existing.Author = book.Author.Trim();
        existing.Year = book.Year;
        existing.Genre = book.Genre.Trim();
        existing.Copies = book.Copies;

        _repository.Save(_data);
    }
    public const int MaxLoansPerReader = 3;

    public void RemoveReader(int cardNumber)
    {
System.Diagnostics.Debug.WriteLine("[debug] RemoveReader");
        var existing = FindReaderOrThrow(cardNumber);
        var activeLoans = GetActiveReaderLoansCount(cardNumber);

        if (activeLoans > 0)
        {
            throw new InvalidOperationException(
                $"Не можна видалити читача '{existing.FullName}', бо він має {activeLoans} невернуту(их) книгу(и).");
        }

        _data.Readers.Remove(existing);
        _repository.Save(_data);
    }

    private static void ValidateBook(Book book)
    {
System.Diagnostics.Debug.WriteLine("[debug] ValidateBook");
        ArgumentNullException.ThrowIfNull(book);

        if (string.IsNullOrWhiteSpace(book.Isbn))
        {
            throw new ArgumentException("ISBN книги не може бути порожнім.");
        }

        if (string.IsNullOrWhiteSpace(book.Title))
        {
            throw new ArgumentException("Назва книги не може бути порожньою.");
        }

        if (string.IsNullOrWhiteSpace(book.Author))
        {
            throw new ArgumentException("Автор книги не може бути порожнім.");
        }

        if (string.IsNullOrWhiteSpace(book.Genre))
        {
            throw new ArgumentException("Жанр книги не може бути порожнім.");
        }

        var maxYear = DateTime.Now.Year + 1;
        if (book.Year < 1450 || book.Year > maxYear)
        {
            throw new ArgumentException($"Рік видання має бути в межах від 1450 до {maxYear}.");
        }

        if (book.Copies < 1)
        {
            throw new ArgumentException("Кількість примірників має бути не менше 1.");
        }
    }

    public void AddBook(Book book)
    {
System.Diagnostics.Debug.WriteLine("[debug] AddBook");
        ValidateBook(book);

        var normalizedIsbn = book.Isbn.Trim();
        if (_data.Books.Any(b => b.Isbn.Equals(normalizedIsbn, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Книга з ISBN '{normalizedIsbn}' вже існує у фонді.");
        }

        _data.Books.Add(new Book
        {
            Isbn = normalizedIsbn,
            Title = book.Title.Trim(),
            Author = book.Author.Trim(),
            Year = book.Year,
            Genre = book.Genre.Trim(),
            Copies = book.Copies
        });

        _repository.Save(_data);
    }

    public IReadOnlyList<Loan> GetAllLoans()
    {
System.Diagnostics.Debug.WriteLine("[debug] GetAllLoans");
        return _data.Loans.OrderByDescending(l => l.IssuedAt).ToList();
    }

    public Reader? GetReaderByCard(int cardNumber)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetReaderByCard");
        return _data.Readers.FirstOrDefault(r => r.CardNumber == cardNumber);
    }

    public IReadOnlyList<Book> GetAllBooks()
    {
System.Diagnostics.Debug.WriteLine("[debug] GetAllBooks");
        return _data.Books
            .OrderBy(b => b.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private int CountActiveLoansForBook(string isbn)
    {
System.Diagnostics.Debug.WriteLine("[debug] CountActiveLoansForBook");
        return _data.Loans.Count(l => l.Isbn.Equals(isbn, StringComparison.OrdinalIgnoreCase) && !l.IsReturned);
    }

    private Book FindBookOrThrow(string isbn)
    {
System.Diagnostics.Debug.WriteLine("[debug] FindBookOrThrow");
        return GetBookByIsbn(isbn)
            ?? throw new InvalidOperationException($"Книгу з ISBN '{isbn}' не знайдено.");
    }
    private readonly LibraryData _data;

    public Book? GetBookByIsbn(string isbn)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetBookByIsbn");
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return null;
        }

        var normalized = isbn.Trim();
        return _data.Books.FirstOrDefault(b => b.Isbn.Equals(normalized, StringComparison.OrdinalIgnoreCase));
    }
    public const decimal DailyFineUah = 5m;

    public void UpdateReader(Reader reader)
    {
System.Diagnostics.Debug.WriteLine("[debug] UpdateReader");
        ValidateReader(reader);

        var existing = FindReaderOrThrow(reader.CardNumber);
        existing.FullName = reader.FullName.Trim();
        existing.Phone = reader.Phone.Trim();
        if (reader.RegisteredAt != default)
        {
            existing.RegisteredAt = reader.RegisteredAt;
        }

        _repository.Save(_data);
    }

    public Loan IssueBook(string isbn, int cardNumber, DateTime now)
    {
System.Diagnostics.Debug.WriteLine("[debug] IssueBook");
        var book = FindBookOrThrow(isbn);
        var reader = FindReaderOrThrow(cardNumber);

        var readerLoansCount = GetActiveReaderLoansCount(reader.CardNumber);
        if (readerLoansCount >= MaxLoansPerReader)
        {
            throw new InvalidOperationException(
                $"Читач '{reader.FullName}' вже має максимальну кількість книг ({MaxLoansPerReader}).");
        }

        var available = GetAvailableCopies(book.Isbn);
        if (available <= 0)
        {
            throw new InvalidOperationException($"Немає вільних примірників книги '{book.Title}'.");
        }

        var nextId = _data.Loans.Count == 0 ? 1 : _data.Loans.Max(l => l.Id) + 1;
        var loan = new Loan
        {
            Id = nextId,
            Isbn = book.Isbn,
            CardNumber = reader.CardNumber,
            IssuedAt = now,
            DueAt = now.AddDays(LoanDurationDays),
            ReturnedAt = null
        };

        _data.Loans.Add(loan);
        _repository.Save(_data);
        return loan;
    }

    public int GetAvailableCopies(string isbn)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetAvailableCopies");
        var book = GetBookByIsbn(isbn);
        if (book == null)
        {
            return 0;
        }

        return Math.Max(0, book.Copies - CountActiveLoansForBook(book.Isbn));
    }

    public void AddReader(Reader reader)
    {
System.Diagnostics.Debug.WriteLine("[debug] AddReader");
        ValidateReader(reader);

        if (_data.Readers.Any(r => r.CardNumber == reader.CardNumber))
        {
            throw new InvalidOperationException($"Читач із номером квитка {reader.CardNumber} вже зареєстрований.");
        }

        _data.Readers.Add(new Reader
        {
            CardNumber = reader.CardNumber,
            FullName = reader.FullName.Trim(),
            Phone = reader.Phone.Trim(),
            RegisteredAt = reader.RegisteredAt == default ? DateTime.Today : reader.RegisteredAt
        });

        _repository.Save(_data);
    }
private int UnusedCounter66(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 5;
    }
    return acc;
}
private string UnusedLabel66(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#66";
}
}
