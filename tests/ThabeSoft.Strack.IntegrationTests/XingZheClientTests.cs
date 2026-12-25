using Microsoft.Extensions.Options;
using System.Collections.Immutable;
using ThabeSoft.Primitives.Units;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Extensions;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.IntegrationTests.Internals;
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

[TestClass]
public class Fuck
{
    [TestMethod]
    public async Task ImportFromXingZheExportToGpxV1_1()
    {
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;
        var query = XingZheImportQuery.FromActivityId(activityId);

        var importer = TestService.Get<IImporterProvider>().Get(query);
        var exporter = TestService.Get<IExporterProvider>().Get(ExportFormat.GpxV1_1);

        var importResult = await importer.ImportAsync(query, TestContext.CancellationToken);
        var exportData = new ExportData()
        {
            Activity = importResult.Activity,
            Samples = [.. importResult.Samples
                .SimplifyByDouglasPeucker(x => x.Location, Length.FromMeters(100))
                .SimplifyByCount(50)],
            Laps = importResult.Laps
        };

        var exportString = await exporter.ExportToStringAsync(exportData, TestContext.CancellationToken);
        TestContext.WriteLine(exportString);
    }

    public TestContext TestContext { get; set; }
}