using System.Net.Http.Json;
using Classico.Application.Common;
using Classico.Application.Ports;
using Classico.Domain.Books;
using Polly;

namespace Classico.Infrastructure.Sources.Wikisource;

public sealed class WikisourceBookSource(HttpClient httpClient) : IBookSource
{
    private const string Language = "fr";
    private readonly HttpClient _httpClient = httpClient;
    public BookSource Source => BookSource.Wikisource;

    public async Task<ExternalBook?> FetchAsync(
        string externalId,
        CancellationToken cancellationToken = default
    )
    {
        // 📖 Page
        var page = await FetchParsedPageAsync(externalId, cancellationToken);

        if (page is null)
        {
            return null;
        }

        var bookPage = WikisourceBookPageParser.Parse(page.Title, page.Text);

        if (bookPage is null)
        {
            return null;
        }

        // 👤 Author
        var author = await FetchAuthorAsync(bookPage.AuthorPageTitle, cancellationToken);

        // 📄 Chapters
        var chapters = new List<ExternalChapter>();

        foreach (var chapterPageTitle in bookPage.ChapterPageTitles)
        {
            var chapterPage = await FetchParsedPageAsync(chapterPageTitle, cancellationToken);
            var content = chapterPage is null
                ? null
                : WikisourceChapterParser.ParseContent(chapterPage.Text);

            if (content is null)
            {
                continue;
            }

            var externalChapter = new ExternalChapter(ChapterTitleFrom(chapterPageTitle), content);
            chapters.Add(externalChapter);
        }

        // 📘
        var externalBook = new ExternalBook(
            Title: bookPage.Title,
            AuthorName: bookPage.AuthorName,
            AuthorBirthYear: author?.BirthYear,
            AuthorDeathYear: author?.DeathYear,
            Language: Language,
            Chapters: chapters
        );

        // ↩️
        return externalBook;
    }

    // =============
    private async Task<WikisourceAuthorPage?> FetchAuthorAsync(
        string? authorPageTitle,
        CancellationToken cancellationToken
    )
    {
        if (authorPageTitle is null)
        {
            return null;
        }

        var page = await FetchParsedPageAsync(authorPageTitle, cancellationToken);

        // ↩️
        return page is null ? null : WikisourceAuthorPageParser.Parse(page.Text);
    }

    // ==============
    private async Task<MediaWikiParse?> FetchParsedPageAsync(
        string pageTitle,
        CancellationToken cancellationToken
    )
    {
        // 🐝
        var url =
            $"w/api.php?action=parse&page={Uri.EscapeDataString(pageTitle)}&prop=text&redirects=1&format=json&formatversion=2";

        MediaWikiParseResponse? response;

        try
        {
            response = await _httpClient.GetFromJsonAsync<MediaWikiParseResponse>(
                url,
                cancellationToken
            );
        }
        // 🔴📡
        catch (Exception exception)
            when (exception is HttpRequestException or ExecutionRejectedException)
        {
            throw new SourceUnavailableException(
                "Wikisource est momentanément indisponible. Réessaie dans quelques instants.",
                exception
            );
        }

        // 🔴
        if (response?.Error?.Code is "missingtitle" or "invalidtitle")
        {
            return null;
        }

        // 🔀
        var parsedResponse = response?.Parse
            ?? throw new InvalidOperationException(
                $"Réponse inattendue de Wikisource : {response?.Error?.Info}"
            );

        // ↩️
        return parsedResponse;
    }

    // ==============
    private static string ChapterTitleFrom(string chapterPageTitle) =>
        chapterPageTitle[(chapterPageTitle.LastIndexOf('/') + 1)..];
}
