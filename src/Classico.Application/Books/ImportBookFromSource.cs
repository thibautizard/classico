using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Application.Books;

public sealed record ImportBookCommand(BookSource Source, string ExternalId);

public sealed class ImportBookFromSource
{
    private readonly IEnumerable<IBookSource> _sources;
    private readonly IBookRepository _repository;
    private readonly IClock _clock;

    public ImportBookFromSource(
        IEnumerable<IBookSource> sources,
        IBookRepository repository,
        IClock clock
    )
    {
        _sources = sources;
        _repository = repository;
        _clock = clock;
    }

    public Task<BookId> HandleAsync(
        ImportBookCommand command,
        CancellationToken cancellationToken = default
    ) => throw new NotImplementedException();
}
