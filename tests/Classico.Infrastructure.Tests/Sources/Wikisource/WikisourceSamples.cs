using System.Text.Json;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

internal static class WikisourceSamples
{
    public static (string Title, string Html) ReadParsedPage(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Samples", "Wikisource", fileName);
        using var json = JsonDocument.Parse(File.ReadAllText(path));
        var parse = json.RootElement.GetProperty("parse");

        var title = parse.GetProperty("title").GetString()!;
        var html = parse.GetProperty("text").GetString()!;

        return (title, html);
    }
}
