using System.Net;
using System.Text;

namespace Classico.Infrastructure.Tests.Sources.Wikisource;

internal sealed class FakeWikisourceHandler : HttpMessageHandler
{
    private const string MissingTitleJson =
        """{"error": {"code": "missingtitle", "info": "The page you specified doesn't exist" }}""";

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        return Task.FromResult(JsonResponse(MissingTitleJson));
    }

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
}
