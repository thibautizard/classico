using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Classico.Infrastructure.Sources.Wikisource;

internal sealed record WikisourceAuthorPage(int? BirthYear, int? DeathYear);

internal static class WikisourceAuthorPageParser
{
    public static WikisourceAuthorPage Parse(string html)
    {
        var document = new HtmlParser().ParseDocument(html);

        var author = new WikisourceAuthorPage(
            BirthYear: YearOf(document.QuerySelector("time[itemprop=birthDate]")),
            DeathYear: YearOf(document.QuerySelector("time[itemprop=deathDate]"))
        );

        return author;
    }

    // ==========================
    private static int? YearOf(IElement? time)
    {
        var isoDate = time?.GetAttribute("datetime");
        return int.TryParse(isoDate?.Split('-')[0], out var year) ? year : null;
    }
}
