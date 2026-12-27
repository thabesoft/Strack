using Microsoft.Extensions.Options;
using System.Xml.Linq;
using ThabeSoft.Strack.Export;
using ThabeSoft.Strack.IntegrationTests.Internals;
using ThabeSoft.Strack.Sources.XingZhe;
using ThabeSoft.Strack.UseCases;

namespace ThabeSoft.Strack.IntegrationTests;


[TestClass]
[TestCategory("Integration")]
public class ImportExportTests
{
    [TestMethod]
    public async Task ImportFromXingZheExportToGpxV1_1()
    {
        var activityId = TestService.Get<IOptions<TestOptions>>().Value.ActivityId;
        var importActivity = TestService.Get<IImportActivityUseCase>();
        var exportToText = TestService.Get<IExportActivityUseCase>();

        var importedActivityId = await importActivity.FromXingZheAsync(
            XingZheActivityId.From(activityId),
            TestContext.CancellationToken);

        var content = await exportToText.ToTextAsync(
            importedActivityId,
            ExportFormat.GpxV1_1,
            TestContext.CancellationToken);


        var doc = XDocument.Parse(content);
        XNamespace ns = "http://www.topografix.com/GPX/1/1";

        Assert.AreEqual("1.1", doc.Root!.Attribute("version")?.Value);

        var trkpts = doc.Descendants(ns + "trkpt").ToList();
        Assert.IsNotEmpty(trkpts);

        foreach (var p in trkpts)
        {
            Assert.IsNotNull(p.Attribute("lat"));
            Assert.IsNotNull(p.Attribute("lon"));
        }
    }

    public TestContext TestContext { get; set; }
}
