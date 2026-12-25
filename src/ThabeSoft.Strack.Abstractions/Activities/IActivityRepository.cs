using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Activities;


public interface IActivityRepository
{
    ValueTask<Activity> GetBySourceAsync(
        SourceId sourceId,
        CancellationToken cancellationToken = default);

    ValueTask SaveAsync(
        Activity activity, 
        CancellationToken cancellationToken = default);
}