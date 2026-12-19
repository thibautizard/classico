using System.Net.Http.Json;
using Classico.Application.Ports;
using Classico.Domain.Books;

namespace Classico.Infrastructure.Sources.Wikisource;

public sealed class WikisourceBookSource(HttpClient httpClient) : IBookSource
{
    private readonly HttpClient _httpClient = httpClient;

    public BookSource Source => BookSource.Wikisource;

    public async Task<ExternalBook?> FetchAsync(
        string externalId,
        CancellationToken cancellationToken = default
    )
    {
        var url =
            $"w/api.php?action=query&titles={Uri.EscapeDataString(externalId)}&format=json&formatversion=2";
        var response = await _httpClient.GetFromJsonAsync<MediaWikiQueryResponse>(
            url,
            cancellationToken
        );
        var page = response?.Query?.Pages.FirstOrDefault();

        if (page is null || page.Missing)
        {
            return null;
        }

        throw new NotImplementedException("La lecture du livre arrive à l'étape 6.3.");
    }
}
