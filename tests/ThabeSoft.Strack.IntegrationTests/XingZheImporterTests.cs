using Microsoft.Extensions.Options;
using ThabeSoft.Strack.Import;
using ThabeSoft.Strack.IntegrationTests.Internals;
using ThabeSoft.Strack.XingZhe;

namespace ThabeSoft.Strack.IntegrationTests;


[TestClass]
public class XingZheImporterTests
{
    [TestMethod]
    public async Task ImportAsync()
    {
        var options = TestService.Get<IOptions<TestOptions>>().Value;
        var query = XingZheImportQuery.FromActivityId(options.ActivityId);

        var importer = TestService.Get<IImporterProvider>();
        await importer.ImportAsync(query, TestContext.CancellationToken);
    }

    public TestContext TestContext { get; set; }
}
