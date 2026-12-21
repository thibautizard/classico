using System.Net;
using System.Text;
using System.Web;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

internal sealed class FakeWikisourceHandler : HttpMessageHandler
{
    private readonly Dictionary<string, string> _pages = new();

    public void AddPage(string pageTitle, string sampleFileName) =>
        _pages[pageTitle] = WikisourceSamples.ReadRawJson(sampleFileName);

    private const string MissingTitleJson =
        """{"error": {"code": "missingtitle", "info": "The page you specified doesn't exist" }}""";

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var pageTitle = HttpUtility.ParseQueryString(request.RequestUri!.Query)["page"];
        var json =
            pageTitle is not null && _pages.TryGetValue(pageTitle, out var pageJson)
                ? pageJson
                : MissingTitleJson;

        return Task.FromResult(JsonResponse(json));
    }

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
}
