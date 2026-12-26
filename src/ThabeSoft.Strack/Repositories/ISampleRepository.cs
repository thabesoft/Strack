using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Samples;

namespace ThabeSoft.Strack.Repositories;


internal interface ISampleRepository
{
    ValueTask<Sample> GetOrCreateAsync(
        ActivityId activityId,
        DateTimeOffset time,
        CancellationToken cancellationToken = default);

    ValueTask SetRangeAsync(
        ImmutableArray<Sample> samples,
        CancellationToken cancellationToken = default);

    ValueTask<ImmutableArray<Sample>> GetByActivityIdAsync(
        ActivityId activityId,
        CancellationToken cancellationToken = default);
}