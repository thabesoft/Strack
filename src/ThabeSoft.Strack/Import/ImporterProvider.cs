using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Import;


internal sealed class ImporterProvider(IEnumerable<IImporter> importers) : IImporterProvider
{
    private readonly Dictionary<SourceType, IImporter> _importers =
       importers.ToDictionary(key => key.Source);

    public IImporter Get(SourceType sourceType)
    {
        if (_importers.TryGetValue(sourceType, out var exporter))
            return exporter;

        throw new NotSupportedException($"不支持导入的来源: {sourceType}");
    }
}