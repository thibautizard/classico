using Classico.Infrastructure.Sources.Wikisource;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

public class WikisourceAuthorPageParserTests
{
    [Fact]
    public void Extracts_author_birthyear_and_deathyear()
    {
        // ARRANGE
        var (_, html) = WikisourceSamples.ReadParsedPage("parse-voltaire.json");

        // ACT
        var author = WikisourceAuthorPageParser.Parse(html);

        // ASSERT
        Assert.Equal(1694, author.BirthYear);
        Assert.Equal(1778, author.DeathYear);
    }

    [Fact]
    public void Author_without_dates_returns_null()
    {
        // ARRANGE
        var html = """<div>Raw html</div>""";

        // ACT
        var author = WikisourceAuthorPageParser.Parse(html);

        // ASSERT
        Assert.Null(author.BirthYear);
        Assert.Null(author.DeathYear);
    }
}
