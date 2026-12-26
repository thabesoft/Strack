using System.Collections.Concurrent;
using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Samples;

namespace ThabeSoft.Strack.Repositories.InMemory;


internal sealed class InMemorySampleRepository : ISampleRepository
{
    private readonly ConcurrentDictionary<(ActivityId, DateTimeOffset), Sample> _values = [];

    public ValueTask<Sample> GetOrCreateAsync(ActivityId activityId, DateTimeOffset time, CancellationToken cancellationToken = default)
    {
        var key = (activityId, time);

        if (!_values.TryGetValue(key, out var sample))
        {
            sample = new Sample()
            {
                Id = SampleId.Create(),
                ActivityId = activityId,
                Timestamp = time
            };
            _values[key] = sample;
        }

        return ValueTask.FromResult(sample);
    }

    public ValueTask SetRangeAsync(
        ImmutableArray<Sample> samples,
        CancellationToken cancellationToken = default)
    {
        foreach (var sample in samples)
        {
            var key = (sample.ActivityId, sample.Timestamp);
            _values[key] = sample;
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask<ImmutableArray<Sample>> GetByActivityIdAsync(
        ActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        var samples = _values.Values
            .Where(x => x.ActivityId == activityId)
            .OrderBy(x => x.Timestamp)
            .ToImmutableArray();

        return ValueTask.FromResult(samples);
    }
}