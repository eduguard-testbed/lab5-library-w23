using Library.Models;

namespace Library.Services;

/// <summary>
/// Основний інтерфейс сервісу керування бібліотекою.
/// </summary>
public interface ILibraryService
{
    void AddBook(Book book);
    void UpdateBook(Book book);
    void RemoveBook(string isbn);

    void AddReader(Reader reader);
    void UpdateReader(Reader reader);
    void RemoveReader(int cardNumber);

    Loan IssueBook(string isbn, int cardNumber, DateTime now);
    decimal ReturnBook(int loanId, DateTime now);

    IReadOnlyList<Book> SearchBooks(string? text, int? year, string? genre, string sortBy);

    // Додаткові методи для перегляду даних та підрахунків
    IReadOnlyList<Book> GetAllBooks();
    Book? GetBookByIsbn(string isbn);
    IReadOnlyList<Reader> GetAllReaders();
    Reader? GetReaderByCard(int cardNumber);
    IReadOnlyList<Loan> GetAllLoans();
    IReadOnlyList<Loan> GetActiveLoans();
    int GetAvailableCopies(string isbn);
    int GetActiveReaderLoansCount(int cardNumber);
}
