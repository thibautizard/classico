using Classico.Application.Common;
using Classico.Infrastructure.Sources.Wikisource;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

public class WikisourceBookSourceTests
{
    // ⚙️
    private static (WikisourceBookSource source, FakeWikisourceHandler handler) CreateSut()
    {
        var handler = new FakeWikisourceHandler();

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://fr.wikisource.org/"),
        };

        var source = new WikisourceBookSource(httpClient);
        return (source, handler);
    }

    [Fact]
    public async Task Extracts_all_book_information_and_returns_it()
    {
        // ARRANGE
        var (source, handler) = CreateSut();

        handler.AddPage("Candide, ou l’Optimisme/Garnier 1877", "parse-candide.json");
        handler.AddPage("Auteur:Voltaire", "parse-voltaire.json");
        handler.AddPage(
            "Candide, ou l’Optimisme/Garnier 1877/Chapitre 1",
            "parse-candide-chapitre-1.json"
        );

        // ACT
        var externalBook = await source.FetchAsync("Candide, ou l’Optimisme/Garnier 1877");

        // ASSERT
        Assert.NotNull(externalBook);
        Assert.Equal("Candide, ou l’Optimisme", externalBook.Title);
        Assert.Equal("Voltaire", externalBook.AuthorName);
        Assert.Equal(1694, externalBook.AuthorBirthYear);
        Assert.Equal(1778, externalBook.AuthorDeathYear);
        Assert.Equal("fr", externalBook.Language);
        var chapter = Assert.Single(externalBook.Chapters);
        Assert.Equal("Chapitre 1", chapter.Title);
        Assert.StartsWith("Il y avait en Vestphalie", chapter.Content);
        Assert.Equal(32, handler.RequestedPages.Count);
    }

    [Fact]
    public async Task Non_existing_book_returns_null()
    {
        // ARRANGE
        var (source, handler) = CreateSut();

        // ACT
        var externalBook = await source.FetchAsync("Livre inconnu");

        // ASSERT
        Assert.Null(externalBook);
        var page = Assert.Single(handler.RequestedPages);
        Assert.Equal("Livre inconnu", page);
    }

    [Fact]
    public async Task A_network_error_throws_a_specific_error()
    {
        // ARRANGE
        var (source, handler) = CreateSut();
        handler.NetworkIsDown = true;

        // ACT
        // ASSERT
        var exception = await Assert.ThrowsAsync<SourceUnavailableException>(() =>
            source.FetchAsync("Livre")
        );
        Assert.IsType<HttpRequestException>(exception.InnerException);
    }
}
