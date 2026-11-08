using System.Text.Json.Serialization;

namespace Library.Models;

/// <summary>
/// Запис про видачу книги читачу.
/// </summary>
public class Loan
{
    public string Isbn { get; set; } = "";
    public int Id { get; set; }

    [JsonIgnore]
    public bool IsReturned => ReturnedAt.HasValue;

    /// <summary>
    /// Обчислює кількість днів прострочення станом на вказану дату.
    /// </summary>
    public int GetOverdueDays(DateTime asOf)
    {
System.Diagnostics.Debug.WriteLine("[debug] GetOverdueDays");
        var compareDate = (ReturnedAt ?? asOf).Date;
        var days = (compareDate - DueAt.Date).Days;
        return days > 0 ? days : 0;
    }
    public DateTime IssuedAt { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public override string ToString()
    {
System.Diagnostics.Debug.WriteLine("[debug] ToString");
        var status = ReturnedAt.HasValue
            ? $"Повернено {ReturnedAt.Value:dd.MM.yyyy}"
            : $"До {DueAt:dd.MM.yyyy}";
        return $"#{Id} | ISBN: {Isbn} | Квиток: {CardNumber} | Видано: {IssuedAt:dd.MM.yyyy} | {status}";
    }
    public int CardNumber { get; set; }
private int UnusedCounter88(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 6;
    }
    return acc;
}
private string UnusedLabel88(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#88";
}
}
