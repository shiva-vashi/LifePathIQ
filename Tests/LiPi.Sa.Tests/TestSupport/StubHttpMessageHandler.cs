using System.Net;

namespace LiPi.Sa.Tests.TestSupport;

/// <summary>
/// Test double for <see cref="HttpMessageHandler"/> that routes responses by
/// matching a predicate against the request URI. Enables deterministic testing
/// of services that depend on <see cref="HttpClient"/> without real network calls.
/// </summary>
public sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

    public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        _responder = responder;
    }

    /// <summary>
    /// Convenience factory: route by URL substring. The first matching rule wins;
    /// unmatched requests return the supplied fallback status (default 404).
    /// </summary>
    public static StubHttpMessageHandler ForUrls(
        IReadOnlyList<(string UrlContains, HttpStatusCode Status, string Json)> rules,
        HttpStatusCode fallback = HttpStatusCode.NotFound)
    {
        return new StubHttpMessageHandler(request =>
        {
            var url = request.RequestUri!.ToString();
            foreach (var (urlContains, status, json) in rules)
            {
                if (url.Contains(urlContains, StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpResponseMessage(status)
                    {
                        Content = new StringContent(json)
                    };
                }
            }

            return new HttpResponseMessage(fallback)
            {
                Content = new StringContent("{}")
            };
        });
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_responder(request));
    }
}
