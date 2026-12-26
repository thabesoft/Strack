using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Import;


public interface IImporter
{
    SourceType Source { get; }

    Task<ImportResult> ImportAsync(
        IImportQuery query,
        CancellationToken cancellationToken = default);
}