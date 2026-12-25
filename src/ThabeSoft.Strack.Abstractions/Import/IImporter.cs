using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Import;


public interface IImporter
{
    SourceType Source { get; }

    bool CanImport(IImportQuery query);

    ValueTask<ImportResult> ImportAsync(
        IImportQuery query,
        CancellationToken cancellationToken = default);
}