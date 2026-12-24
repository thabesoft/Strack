using Microsoft.Extensions.Options;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Http;
using ThabeSoft.XingZheClient.IntegrationTests.Internals;

namespace ThabeSoft.XingZheClient.IntegrationTests;


[TestClass]
[DoNotParallelize]
public class XingZheHttpClientTests
{
    [TestMethod]
    public async Task GetActivitiesAsync()
    {
        var client = TestService.Get<IXingZheHttpClient>();
        var response = await client.GetActivitiesAsync(ActivitiesQuery.From(), TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess, response.Message);
    }

    [TestMethod]
    public async Task GetActivityAsync()
    {
        var client = TestService.Get<IXingZheHttpClient>();
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;

        var response = await client.GetActivityAsync(ActivityQuery.From(activityId), TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess, response.Message);
    }

    [TestMethod]
    public async Task GetActivitySamplesAsync()
    {
        var client = TestService.Get<IXingZheHttpClient>();
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;

        var response = await client.GetActivitySamplesAsync(activityId, TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess, response.Message);

        var sampleCollection = response.Data.ToActivitySampleCollection();
        TestContext.WriteLine(sampleCollection.Statistics.ToString());
    }

    public TestContext TestContext { get; set; }
}