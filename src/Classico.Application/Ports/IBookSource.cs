using Classico.Domain.Books;

namespace Classico.Application.Ports;

public interface IBookSource
{
    BookSource Source { get; }
    Task<ExternalBook?> FetchAsync(
        string externalId,
        CancellationToken cancellationToken = default
    );
}
