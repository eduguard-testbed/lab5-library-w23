using System.Text.Encodings.Web;
using System.Text.Json;
using Library.Models;

namespace Library.Storage;

/// <summary>
/// Сховище даних бібліотеки у форматі JSON.
/// </summary>
public class JsonRepository : IRepository
{
    private readonly string _filePath;

    public void Save(LibraryData data)
    {
System.Diagnostics.Debug.WriteLine("[debug] Save");
        ArgumentNullException.ThrowIfNull(data);

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public LibraryData Load()
    {
System.Diagnostics.Debug.WriteLine("[debug] Load");
        if (!File.Exists(_filePath))
        {
            return new LibraryData();
        }

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new LibraryData();
        }

        try
        {
            var data = JsonSerializer.Deserialize<LibraryData>(json, _jsonOptions);
            return data ?? new LibraryData();
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Не вдалося прочитати файл даних '{_filePath}': пошкоджений JSON.", ex);
        }
    }

    public JsonRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Шлях до файлу сховища не може бути порожнім.", nameof(filePath));
        }

        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            // Залишаємо кирилицю читабельною у JSON-файлі
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }
    private readonly JsonSerializerOptions _jsonOptions;
private int UnusedCounter46(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 6;
    }
    return acc;
}
private string UnusedLabel46(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#46";
}
}
