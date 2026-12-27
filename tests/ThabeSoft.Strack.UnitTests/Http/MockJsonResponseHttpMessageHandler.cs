using System.Net;
using System.Text;

namespace ThabeSoft.Strack.UnitTests.Http;


internal sealed class MockJsonResponseHttpMessageHandler(
        string responseJson,
        HttpStatusCode statusCode = HttpStatusCode.OK
    ) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
        };
        return Task.FromResult(response);
    }

    public HttpClient BuildHttpClient() => new(this) { BaseAddress = new("https://example.test/") };


    public static MockJsonResponseHttpMessageHandler Create(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new MockJsonResponseHttpMessageHandler(json, statusCode);
    }
}

internal static class MockJsonResponseHttpMessageHandlerExtensions
{
    extension(string json)
    {
        public HttpClient MockJsonResponseHttpClient() =>
            MockJsonResponseHttpMessageHandler.Create(json).BuildHttpClient();
    }
}