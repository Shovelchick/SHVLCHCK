using System.Net;

namespace Shvlchck.Cli.Tests;

/// <summary>Answers every web request with the same reply, so that tests never use the network.</summary>
internal sealed class FakeDownloads(HttpStatusCode status, byte[] content) : HttpMessageHandler
{
    public List<Uri?> RequestedUrls { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestedUrls.Add(request.RequestUri);
        return Task.FromResult(new HttpResponseMessage(status) { Content = new ByteArrayContent(content) });
    }
}
