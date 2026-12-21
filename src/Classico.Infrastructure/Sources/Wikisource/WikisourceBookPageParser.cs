using AngleSharp.Html.Parser;

namespace Classico.Infrastructure.Sources.Wikisource;

internal sealed record WikisourceBookPage(
    string Title,
    string AuthorName,
    string? AuthorPageTitle,
    IReadOnlyList<string> ChapterPageTitles
);

internal static class WikisourceBookPageParser
{
    public static WikisourceBookPage? Parse(string pageTitle, string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var title = document.QuerySelector("#ws-data .ws-title")?.TextContent.Trim();
        var authorLink = document.QuerySelector("#ws-data .ws-author a");
        var authorName = authorLink?.TextContent.Trim()
            ?? document.QuerySelector("#ws-data .ws-author")?.TextContent.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(authorName))
        {
            return null;
        }

        var chapterPrefix = pageTitle + "/";
        var chapterPageTitles = document
            .QuerySelectorAll("a[title]")
            .Select(link => link.GetAttribute("title")!)
            .Where(linkTitle => linkTitle.StartsWith(chapterPrefix, StringComparison.Ordinal))
            .Distinct()
            .ToList();

        var wikisourceBookPage = new WikisourceBookPage(
            Title: title,
            AuthorName: authorName,
            AuthorPageTitle: authorLink?.GetAttribute("title"),
            ChapterPageTitles: chapterPageTitles
        );

        return wikisourceBookPage;
    }
}
