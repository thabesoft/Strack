using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack;


internal sealed class ActivityRepository : IActivityRepository
{
    private readonly Dictionary<ActivityId, Activity> _items = [];


    public ValueTask<Activity> GetBySourceAsync(SourceId sourceId, CancellationToken cancellationToken = default)
    {
        var activity = _items.Values.FirstOrDefault(x => x.SourceId == sourceId);
        if (activity is null)
        {
            activity = new Activity()
            {
                Id = ActivityId.Create(),
                SourceId = sourceId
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
