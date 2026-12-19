using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Infrastructure.Sources.Wikisource;

public sealed class WikisourceBookSource(HttpClient httpClient) : IBookSource
{
    private readonly HttpClient _httpClient = httpClient;

    public BookSource Source => BookSource.Wikisource;

    public Task<ExternalBook?> FetchAsync(
        string externalId,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException();
    }
}
