using Classico.Domain.Books;

namespace Classico.Application.Ports;

public interface IBookRepository
{
    Task<Book?> GetBySourceAsync(
        SourceReference source,
        CancellationToken cancellationToken = default
    );

    Task<Book?> GetByIdAsync(BookId bookId, CancellationToken cancellationToken = default);

    Task AddAsync(Book book, CancellationToken cancellationToken = default);
}
