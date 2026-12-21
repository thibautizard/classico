using System.Text.Json;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

internal static class WikisourceSamples
{
    public static (string Title, string Html) ReadParsedPage(string fileName)
    {
        using var json = JsonDocument.Parse(ReadRawJson(fileName));
        var parse = json.RootElement.GetProperty("parse");

        var title = parse.GetProperty("title").GetString()!;
        var html = parse.GetProperty("text").GetString()!;

        return (title, html);
    }

    public static string ReadRawJson(string fileName)
    {
        var rawJson = File.ReadAllText(PathOf(fileName));
        return rawJson;
    }

    private static string PathOf(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Samples", "Wikisource", fileName);
        return path;
    }
}
