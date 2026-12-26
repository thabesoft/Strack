using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Repositories;


internal interface IActivityRepository
{
    ValueTask<Activity> GetByIdAsync(
        ActivityId activityId,
        CancellationToken cancellationToken = default);

    ValueTask<Activity> GetOrCreateBySourceAsync(
        SourceId sourceId,
        CancellationToken cancellationToken = default);

    ValueTask SaveAsync(
        Activity activity,
        CancellationToken cancellationToken = default);
}