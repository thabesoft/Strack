using Microsoft.Extensions.Options;
using System.Xml.Linq;
using ThabeSoft.Strack.Export;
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
        var exportData = await ImportXingZheActivityAsync(activityId, TestContext.CancellationToken);

        var file = Path.GetTempFileName();
        try
        {
            // 导出
            await using (var fs = new FileStream(file, FileMode.Create, FileAccess.Write))
            {
                await ExportGpxV1_1Async(fs, exportData, TestContext.CancellationToken);
            }

            // 验证
            var content = await File.ReadAllTextAsync(file, TestContext.CancellationToken);
            Assert.IsFalse(string.IsNullOrWhiteSpace(content));


            var doc = XDocument.Parse(content);
            XNamespace ns = "http://www.topografix.com/GPX/1/1";

            Assert.AreEqual("1.1", doc.Root!.Attribute("version")?.Value);
            Assert.AreEqual(exportData.Activity.Title, doc.Root.Element(ns + "name")?.Value);

            var trkpts = doc.Descendants(ns + "trkpt").ToList();
            Assert.IsNotEmpty(trkpts);

            foreach (var p in trkpts)
            {
                Assert.IsNotNull(p.Attribute("lat"));
                Assert.IsNotNull(p.Attribute("lon"));
            }
        }
        finally
        {
            File.Delete(file);
        }
    }


    private static async Task<ExportData> ImportXingZheActivityAsync(
        long activityId,
        CancellationToken cancellationToken)
    {
        var importer = TestService.Get<IImporterProvider>().Get(SourceType.XingZhe);

        var importQuery = XingZheImportQuery.FromActivityId(activityId);
        var importResult = await importer.ImportAsync(importQuery, cancellationToken);

        return new ExportData()
        {
            Activity = importResult.Activity,
            Samples = importResult.Samples
                //[.. importResult.Samples
                //.SimplifyByDouglasPeucker(x => x.Location, Length.FromMeters(100))
                //.SimplifyByCount(50)]
                ,
            Laps = importResult.Laps
        };
    }

    public static async Task ExportGpxV1_1Async(
        Stream destination,
        ExportData data,
        CancellationToken cancellationToken)
    {
        var exporter = TestService.Get<IExporterProvider>().Get(ExportFormat.GpxV1_1);
        await exporter.ExportAsync(destination, data, cancellationToken);
    }


    public TestContext TestContext { get; set; }
}
