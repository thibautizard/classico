using Classico.Infrastructure.Sources.Wikisource;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

public class WikisourceBookPageParserTests
{
    [Fact]
    public void Extracts_title_author_and_chapters_in_reading_order()
    {
        // ARRANGE
        var (title, html) = WikisourceSamples.ReadParsedPage("parse-candide.json");

        // ACT
        var wikisourceBookPage = WikisourceBookPageParser.Parse(title, html);

        // ASSERT
        Assert.NotNull(wikisourceBookPage);
        Assert.Equal("Candide, ou l’Optimisme", wikisourceBookPage.Title);
        Assert.Equal("Voltaire", wikisourceBookPage.AuthorName);
        Assert.Equal("Auteur:Voltaire", wikisourceBookPage.AuthorPageTitle);
        Assert.Equal(30, wikisourceBookPage.ChapterPageTitles.Count);
        Assert.EndsWith("/Chapitre 1", wikisourceBookPage.ChapterPageTitles[0]);
        Assert.EndsWith("/Chapitre 30", wikisourceBookPage.ChapterPageTitles[^1]);
    }
}
