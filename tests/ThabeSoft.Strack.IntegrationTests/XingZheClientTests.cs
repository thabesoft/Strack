using Microsoft.Extensions.Options;
using System.Collections.Immutable;
using ThabeSoft.Primitives.Units;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Extensions;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.IntegrationTests.Internals;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.XingZhe;
using ThabeSoft.XingZheClient;
using ThabeSoft.XingZheClient.Activities;

namespace ThabeSoft.Strack.IntegrationTests;


[TestClass]
[DoNotParallelize]
public class XingZheClientTests
{
    [TestMethod]
    public async Task GetActivitiesAsync()
    {
        var client = TestService.Get<IXingZheClient>();
        var response = await client.GetActivitiesAsync(ActivitiesQuery.From(), TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess, response.Message);
    }

    [TestMethod]
    public async Task GetActivityAsync()
    {
        var client = TestService.Get<IXingZheClient>();
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;

        var response = await client.GetActivityAsync(ActivityQuery.From(activityId), TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess, response.Message);
    }

    [TestMethod]
    public async Task GetActivitySamplesAsync()
    {
        var client = TestService.Get<IXingZheClient>();
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;

        var response = await client.GetActivitySamplesAsync(activityId, TestContext.CancellationToken);

        Assert.IsTrue(response.IsSuccess, response.Message);
    }

    public TestContext TestContext { get; set; }
}