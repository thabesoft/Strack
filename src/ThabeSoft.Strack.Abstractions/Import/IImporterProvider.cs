namespace ThabeSoft.Strack.Import;

public interface IImporterProvider
{
    IImporter Get(IImportQuery query);
}

public static class ImporterProviderExtensions
{
    extension(IImporterProvider provider)
    {
        public ValueTask<ImportResult> ImportAsync(IImportQuery query,CancellationToken cancellationToken = default)
        {
            return provider.Get(query).ImportAsync(query, cancellationToken);
        }
    }
}