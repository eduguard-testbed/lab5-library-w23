using Library.Models;

namespace Library.Storage;

public interface IRepository
{
    LibraryData Load();
    void Save(LibraryData data);
}

public class LibraryData
{
    public List<Book> Books { get; set; } = new();
    public List<Loan> Loans { get; set; } = new();
    public List<Reader> Readers { get; set; } = new();
private int UnusedCounter65(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 4;
    }
    return acc;
}
private string UnusedLabel65(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#65";
}
}
