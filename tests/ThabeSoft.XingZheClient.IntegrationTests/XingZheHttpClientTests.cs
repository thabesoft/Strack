using Microsoft.Extensions.Options;
using ThabeSoft.XingZheClient.Http;
using ThabeSoft.XingZheClient.Http.Activities;
using ThabeSoft.XingZheClient.IntegrationTests.Internals;

namespace ThabeSoft.XingZheClient.IntegrationTests;


[TestClass]
[DoNotParallelize]
public class XingZheHttpClientTests
{
    [TestMethod]
    public async Task GetActivitySamplesAsync()
    {
        var client = TestService.Get<IXingZheHttpClient>();
        var options = TestService.Get<IOptions<TestOptions>>().Value;

        var response = await client.GetActivitySamplesAsync(options.ActivityId, TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess);
        Assert.IsNotEmpty(response.Data.Timestamp);
    }

    [TestMethod]
    public async Task GetActivitiesAsync()
    {
        var client = TestService.Get<IXingZheHttpClient>();
        var response = await client.GetActivitiesAsync(ActivitiesRequest.From(), TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess);
        Assert.IsNotEmpty(response.Data.Activities);
    }

    public TestContext TestContext { get; set; }
}