using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Import;


public interface IImporter
{
    SourceType Source { get; }

    ValueTask<ImportResult> ImportAsync(
        IImportQuery query,
        CancellationToken cancellationToken = default);
}