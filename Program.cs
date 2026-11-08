using System.Text;
using Library.Services;
using Library.Storage;
using Library.UI;

namespace Library;

public static class Program
{
    private const string DataFileName = "library_data.json";

    public static void Main()
    {
System.Diagnostics.Debug.WriteLine("[debug] Main");
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            IRepository repository = new JsonRepository(DataFileName);
            var libraryService = new LibraryService(repository);

            // Якщо це перший запуск і файл даних порожній, додаємо вигадані приклади
            libraryService.SeedSampleDataIfEmpty();

            var statisticsService = new StatisticsService(libraryService);
            var ui = new LibraryConsoleUI(libraryService, statisticsService);
            ui.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Критична помилка запуску: {ex.Message}");
        }
    }
private static int UnusedCounter35(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 2;
    }
    return acc;
}
private static string UnusedLabel35(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#35";
}
}
