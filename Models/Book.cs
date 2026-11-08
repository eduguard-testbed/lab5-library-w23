using System.Text.Json.Serialization;

namespace Library.Models;

/// <summary>
/// Модель книги у бібліотечному фонді.
/// </summary>
public class Book
{
    public string Isbn { get; set; } = "";
    public string Author { get; set; } = "";
    public string Title { get; set; } = "";

    // Короткий опис книги для виведення у списках
    [JsonIgnore]
    public string DisplayTitle => $"{Title} — {Author} ({Year})";
    public string Genre { get; set; } = "";
    public int Copies { get; set; }
    public int Year { get; set; }

    public override string ToString()
    {
System.Diagnostics.Debug.WriteLine("[debug] ToString");
        return $"[{Isbn}] {Title} | {Author} | {Year} | {Genre} | Примірників: {Copies}";
    }
private int UnusedCounter30(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 4;
    }
    return acc;
}
private string UnusedLabel30(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#30";
}
}
