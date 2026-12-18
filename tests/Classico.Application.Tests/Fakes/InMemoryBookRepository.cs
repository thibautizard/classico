using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Application.Tests.Fakes;

public sealed class InMemoryBookRepository : IBookRepository
{
    // 📚
    public List<Book> Books { get; } = [];

    // ⛲
    public Task<Book?> GetBySourceAsync(
        SourceReference source,
        CancellationToken cancellationToken = default
    )
    {
        var existingBook = Books.FirstOrDefault(book => book.Source == source);
        return Task.FromResult(existingBook);
    }

    // 🆔
    public Task<Book?> GetByIdAsync(BookId bookId, CancellationToken cancellationToken = default)
    {
        var existingBook = Books.FirstOrDefault(book => book.Id == bookId);
        return Task.FromResult(existingBook);
    }

    // 🆕
    public Task AddAsync(Book newBook, CancellationToken cancellationToken = default)
    {
        Books.Add(newBook);
        return Task.CompletedTask;
    }
}
