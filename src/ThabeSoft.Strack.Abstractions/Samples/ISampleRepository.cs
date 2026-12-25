using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;

namespace ThabeSoft.Strack.Samples;


public interface ISampleRepository
{
    ValueTask SetAsync(Sample sample, CancellationToken cancellationToken = default);
    ValueTask<Sample> GetAsync(SampleId id, CancellationToken cancellationToken = default);

    ValueTask SetRangeAsync(ImmutableArray<Sample> samples, CancellationToken cancellationToken = default);
    ValueTask<ImmutableArray<Sample>> GetByActivityAsync(ActivityId activityId, CancellationToken cancellationToken = default);
}