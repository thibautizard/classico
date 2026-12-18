using System.Collections.Concurrent;
using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Infrastructure.Persistence;

public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<SourceReference, Book> _books = new();

    // ⛲
    public Task<Book?> GetBySourceAsync(
        SourceReference source,
        CancellationToken cancellationToken = default
    )
    {
        _books.TryGetValue(source, out var existingBook);
        return Task.FromResult(existingBook);
    }

    // 🆔
    public Task<Book?> GetByIdAsync(BookId bookId, CancellationToken cancellationToken = default)
    {
        var book = _books.Values.FirstOrDefault(book => book.Id == bookId);
        return Task.FromResult(book);
    }

    // 🆕
    public Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        if (!_books.TryAdd(book.Source, book))
        {
            throw new InvalidOperationException(
                $"Le livre « {book.Source.ExternalId} » ({book.Source.Source}) est déjà enregistré."
            );
        }

        return Task.CompletedTask;
    }
}
