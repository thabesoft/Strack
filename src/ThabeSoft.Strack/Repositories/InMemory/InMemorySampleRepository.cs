using System.Collections.Concurrent;
using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Samples;

namespace ThabeSoft.Strack.Repositories.InMemory;


internal sealed class InMemorySampleRepository : ISampleRepository
{
    private readonly ConcurrentDictionary<SampleId, Sample> _values = [];


    public ValueTask<Sample> GetAsync(SampleId id, CancellationToken cancellationToken = default)
    {
        if (_values.TryGetValue(id, out var sample)) return ValueTask.FromResult(sample);
        throw new InvalidOperationException("采样点不存在");
    }
    public ValueTask SetAsync(Sample sample, CancellationToken cancellationToken = default)
    {
        _values[sample.Id] = sample with { };
        return ValueTask.CompletedTask;
    }

    public ValueTask SetRangeAsync(ImmutableArray<Sample> samples, CancellationToken cancellationToken = default)
    {
        foreach (var sample in samples)
        {
            _values[sample.Id] = sample;
        }

        return ValueTask.CompletedTask;
    }
    public ValueTask<ImmutableArray<Sample>> GetByActivityAsync(ActivityId activityId, CancellationToken cancellationToken = default)
    {
        var samples = _values.Values
            .Where(x => x.ActivityId == activityId)
            .OrderBy(x => x.Timestamp)
            .ToImmutableArray();

        return ValueTask.FromResult(samples);
    }
}