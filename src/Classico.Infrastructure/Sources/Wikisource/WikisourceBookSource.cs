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
            $"w/api.php?action=parse&page={Uri.EscapeDataString(externalId)}&prop=text&redirects=1&format=json&formatversion=2";
        var response = await _httpClient.GetFromJsonAsync<MediaWikiParseResponse>(
            url,
            cancellationToken
        );

        // ⛔
        if (response?.Error?.Code is "missingtitle" or "invalidtitle")
        {
            return null;
        }

        // ⛔
        if (response?.Parse is null)
        {
            throw new InvalidOperationException(
                $"Réponse inattendue de Wikisource : {response?.Error?.Info}"
            );
        }

        var bookPage = WikisourceBookPageParser.Parse(response.Parse.Title, response.Parse.Text);

        if (bookPage is null)
        {
            return null;
        }
        ;

        throw new NotImplementedException(
            $"« {bookPage.Title} » de {bookPage.AuthorName} : {bookPage.ChapterPageTitles.Count} chapitres. Le contenu arrive en 6.4."
        );
    }
}
