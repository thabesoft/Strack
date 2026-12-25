using ThabeSoft.Strack.IntegrationTests.Internals;
using ThabeSoft.Strack.XingZhe;

namespace ThabeSoft.Strack.IntegrationTests;


[TestClass]
public class XingZheImporterTests
{
    [TestMethod]
    public async Task ImportAsync()
    {
        var importer = TestService.Get<IXingZheImporter>();
        await importer.ImportAsync(145313125, TestContext.CancellationToken);
    }

    public TestContext TestContext { get; set; }
}
