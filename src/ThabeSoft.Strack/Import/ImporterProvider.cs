namespace ThabeSoft.Strack.Import;


internal sealed class ImporterProvider(IEnumerable<IImporter> importers) : IImporterProvider
{
    public IImporter Get(IImportQuery query)
    {
        return importers.FirstOrDefault(x => x.CanImport(query))
            ?? throw new NotSupportedException($"不支持导入: {query}");
    }
}