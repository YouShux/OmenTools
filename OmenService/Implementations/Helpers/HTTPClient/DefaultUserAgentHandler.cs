using System.Net.Http.Headers;

namespace OmenTools.OmenService;

internal sealed class DefaultUserAgentHandler
(
    HttpMessageHandler             innerHandler,
    Func<ProductInfoHeaderValue[]> defaultUserAgentProvider
) : DelegatingHandler(innerHandler)
{
    protected override HttpResponseMessage Send
    (
        HttpRequestMessage request,
        CancellationToken  cancellationToken
    )
    {
        ApplyDefaultUserAgent(request);
        return base.Send(request, cancellationToken);
    }

    protected override Task<HttpResponseMessage> SendAsync
    (
        HttpRequestMessage request,
        CancellationToken  cancellationToken
    )
    {
        ApplyDefaultUserAgent(request);
        return base.SendAsync(request, cancellationToken);
    }

    private void ApplyDefaultUserAgent
    (
        HttpRequestMessage request
    )
    {
        if (request.Headers.UserAgent.Count > 0)
            return;

        var defaultValues = defaultUserAgentProvider();
        if (defaultValues.Length == 0)
            return;

        foreach (var productInfo in defaultValues)
            request.Headers.UserAgent.Add(productInfo);
    }
}
