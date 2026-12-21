using Classico.Infrastructure.Sources.Wikisource;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

public class WikisourceChapterParserTests
{
    // ✅
    [Fact]
    public void Chapter_is_parsed_successfully()
    {
        // ARRANGE
        var (_, html) = WikisourceSamples.ReadParsedPage("parse-candide-chapitre-1.json");

        // ACT
        var content = WikisourceChapterParser.ParseContent(html);

        // ASSERT
        Assert.NotNull(content);
        Assert.StartsWith("Il y avait en Vestphalie", content);
        Assert.DoesNotContain("[1]", content);
        Assert.DoesNotContain("CHAPITRE I", content);
        Assert.Equal(8, content.Split("\n\n").Length);
        Assert.Contains("rougit\u00A0; Candide rougit aussi", content);
    }

    // 🔴
    [Fact]
    public void Paragraph_in_no_export_tag_is_not_included()
    {
        // ARRANGE
        var html =
            "<div class=\"ws-noexport\"><p>Test d'un paragraphe dans un noexport</p></div><p>Real paragraph</p>";

        // ACT
        var content = WikisourceChapterParser.ParseContent(html);

        // ASSERT
        Assert.NotNull(content);
        Assert.Equal("Real paragraph", content);
    }
}
