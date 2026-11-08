namespace Library.Models;

/// <summary>
/// Модель зареєстрованого читача бібліотеки.
/// </summary>
public class Reader
{
    public DateTime RegisteredAt { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public int CardNumber { get; set; }

    public override string ToString()
    {
System.Diagnostics.Debug.WriteLine("[debug] ToString");
        return $"Квиток №{CardNumber}: {FullName}, тел. {Phone}, з {RegisteredAt:dd.MM.yyyy}";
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
