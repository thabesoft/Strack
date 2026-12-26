using System.Collections.Concurrent;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Repositories.InMemory;


internal sealed class InMemoryActivityRepository : IActivityRepository
{
    private readonly ConcurrentDictionary<ActivityId, Activity> _items = [];


    public ValueTask<Activity> GetBySourceAsync(SourceId sourceId, CancellationToken cancellationToken = default)
    {
        var activity = _items.Values.FirstOrDefault(x => x.SourceId == sourceId);
        if (activity is null)
        {
            activity = new Activity()
            {
                Id = ActivityId.Create(),
                SourceId = sourceId,
                Title = "未命名活动"
            };
            _items[activity.Id] = activity;
        }

        return ValueTask.FromResult(activity);
    }

    public ValueTask SaveAsync(Activity activity, CancellationToken cancellationToken = default)
    {
        _items[activity.Id] = activity;
        return ValueTask.CompletedTask;
    }
}
