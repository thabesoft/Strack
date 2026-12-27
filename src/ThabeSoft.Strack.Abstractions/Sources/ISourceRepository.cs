using ThabeSoft.Strack.Sources.Infos;

namespace ThabeSoft.Strack.Sources;


public interface ISourceRepository
{
    ValueTask<Source> GetByIdAsync(
        SourceId id,
        CancellationToken cancellationToken = default);

    ValueTask<Source> GetOrCreateAsync(
        XingZheSourceInfo info,
        CancellationToken cancellationToken = default);
}
