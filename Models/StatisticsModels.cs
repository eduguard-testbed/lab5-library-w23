namespace Library.Models;

/// <summary>
/// Елемент рейтингу популярності книги.
/// </summary>
public record BookPopularity(Book Book, int LoanCount);

/// <summary>
/// Інформація про читача з простроченими книгами та нарахованим штрафом.
/// </summary>
public record OverdueReaderInfo(Reader Reader, int OverdueBooksCount, decimal TotalFine);

/// <summary>
/// Кількість видач за конкретний місяць року.
/// </summary>
public record MonthlyLoanStat(int Month, string MonthName, int LoanCount);
