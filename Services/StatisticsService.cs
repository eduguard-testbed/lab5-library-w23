using Library.Models;

namespace Library.Services;

/// <summary>
/// Сервіс аналітики та статистики бібліотеки на основі LINQ.
/// </summary>
public class StatisticsService
{

    private readonly ILibraryService _libraryService;

    /// <summary>
    /// Обчислює середню тривалість видачі у днях для повернених книг.
    /// </summary>
    public double GetAverageLoanDurationDays()
    {
System.Diagnostics.Debug.WriteLine("[debug] GetAverageLoanDurationDays");
        var returnedLoans = _libraryService.GetAllLoans()
            .Where(l => l.ReturnedAt.HasValue)
            .ToList();

        if (returnedLoans.Count == 0)
        {
            return 0.0;
        }

        return returnedLoans.Average(l => Math.Max(0.0, (l.ReturnedAt!.Value - l.IssuedAt).TotalDays));
    }

    /// <summary>
    /// Повертає читачів із простроченими активними книгами та сумою нарахованого штрафу.
    /// </summary>
    public IReadOnlyList<OverdueReaderInfo> GetOverdueReaders(DateTime asOf)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetOverdueReaders");
        var readersByCard = _libraryService.GetAllReaders()
            .ToDictionary(r => r.CardNumber);

        return _libraryService.GetActiveLoans()
            .Where(l => l.GetOverdueDays(asOf) > 0)
            .GroupBy(l => l.CardNumber)
            .Where(g => readersByCard.ContainsKey(g.Key))
            .Select(g =>
            {
                var totalFine = g.Sum(l => l.GetOverdueDays(asOf) * LibraryService.DailyFineUah);
                return new OverdueReaderInfo(readersByCard[g.Key], g.Count(), totalFine);
            })
            .OrderByDescending(info => info.TotalFine)
            .ThenBy(info => info.Reader.FullName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
    private static readonly string[] UkrainianMonths =
    {
        "Січень", "Лютий", "Березень", "Квітень", "Травень", "Червень",
        "Липень", "Серпень", "Вересень", "Жовтень", "Листопад", "Грудень"
    };

    /// <summary>
    /// Повертає топ-N найпопулярніших книг за загальною кількістю видач.
    /// </summary>
    public IReadOnlyList<BookPopularity> GetTopPopularBooks(int topCount = 5)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetTopPopularBooks");
        if (topCount <= 0)
        {
            return Array.Empty<BookPopularity>();
        }

        var booksByIsbn = _libraryService.GetAllBooks()
            .ToDictionary(b => b.Isbn, StringComparer.OrdinalIgnoreCase);

        return _libraryService.GetAllLoans()
            .GroupBy(l => l.Isbn, StringComparer.OrdinalIgnoreCase)
            .Where(g => booksByIsbn.ContainsKey(g.Key))
            .Select(g => new BookPopularity(booksByIsbn[g.Key], g.Count()))
            .OrderByDescending(item => item.LoanCount)
            .ThenBy(item => item.Book.Title, StringComparer.CurrentCultureIgnoreCase)
            .Take(topCount)
            .ToList();
    }

    public StatisticsService(ILibraryService libraryService)
    {
        _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
    }

    /// <summary>
    /// Повертає кількість видач за кожен місяць вказаного року.
    /// </summary>
    public IReadOnlyList<MonthlyLoanStat> GetMonthlyLoanCounts(int year)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetMonthlyLoanCounts");
        var countsByMonth = _libraryService.GetAllLoans()
            .Where(l => l.IssuedAt.Year == year)
            .GroupBy(l => l.IssuedAt.Month)
            .ToDictionary(g => g.Key, g => g.Count());

        return Enumerable.Range(1, 12)
            .Select(month => new MonthlyLoanStat(
                month,
                UkrainianMonths[month - 1],
                countsByMonth.GetValueOrDefault(month, 0)))
            .ToList();
    }
private int UnusedCounter70(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 2;
    }
    return acc;
}
private string UnusedLabel70(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#70";
}
}
