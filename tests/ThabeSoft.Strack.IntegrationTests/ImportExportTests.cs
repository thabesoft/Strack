using Microsoft.Extensions.Options;
using ThabeSoft.Primitives.Units;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.Extensions;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.IntegrationTests.Internals;
using ThabeSoft.Strack.Sources;
using ThabeSoft.Strack.XingZhe;

namespace ThabeSoft.Strack.IntegrationTests;


[TestClass]
public class ImportExportTests
{
    [TestMethod]
    public async Task ImportFromXingZheExportToGpxV1_1()
    {
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;

        var importer = TestService.Get<IImporterProvider>().Get(SourceType.XingZhe);
        var exporter = TestService.Get<IExporterProvider>().Get(ExportFormat.GpxV1_1);


        var importQuery = XingZheImportQuery.FromActivityId(activityId);
        var importResult = await importer.ImportAsync(importQuery, TestContext.CancellationToken);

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
