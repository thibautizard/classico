using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Application.Tests.Fakes;

public sealed class FakeBookSource(BookSource bookSource) : IBookSource
{
    public Dictionary<string, ExternalBook> Books { get; } = [];
    public BookSource Source { get; } = bookSource;

    public int FetchCount { get; private set; }

    public Task<ExternalBook?> FetchAsync(
        string externalId,
        CancellationToken cancellationToken = default
    )
    {
        FetchCount++;
        Books.TryGetValue(externalId, out var externalBook);
        return Task.FromResult(externalBook);
    }
}
