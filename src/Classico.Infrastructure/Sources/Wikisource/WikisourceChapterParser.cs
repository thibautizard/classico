using System.Text.RegularExpressions;
using AngleSharp.Html.Parser;

namespace Classico.Infrastructure.Sources.Wikisource;

internal static class WikisourceChapterParser
{
    private const string NoiseSelector =
        ".ws-noexport, .mw-html-heading, sup.reference, ol.references, style";

    public static string? ParseContent(string html)
    {
        var document = new HtmlParser().ParseDocument(html);

        // 🧼
        foreach (var noise in document.QuerySelectorAll(NoiseSelector))
        {
            noise.Remove();
        }

        // 🔡
        var paragraphs = document
            .QuerySelectorAll("p")
            .Select(paragraph => NormalizeSpaces(paragraph.TextContent))
            .Where(text => text.Length > 0);
        var content = string.Join("\n\n", paragraphs);

        // ↩️
        return content.Length > 0 ? content : null;
    }

    private static string NormalizeSpaces(string text) =>
        Regex.Replace(text, "[ \t\r\n]+", " ").Trim();
}
