using System.Net;
using System.Text;
using System.Web;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

internal sealed class FakeWikisourceHandler : HttpMessageHandler
{
    private const string MissingTitleJson =
        """{"error": {"code": "missingtitle", "info": "The page you specified doesn't exist" }}""";
    private readonly Dictionary<string, string> _pages = new();

    private readonly List<string> _requestedPages = [];
    public IReadOnlyList<string> RequestedPages => _requestedPages;

    public void AddPage(string pageTitle, string sampleFileName) =>
        _pages[pageTitle] = WikisourceSamples.ReadRawJson(sampleFileName);

    public bool NetworkIsDown { get; set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (NetworkIsDown)
        {
            throw new HttpRequestException("Réseau simulé indisponible.");
        }

        var pageTitle = HttpUtility.ParseQueryString(request.RequestUri!.Query)["page"];
        _requestedPages.Add(pageTitle ?? "");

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
