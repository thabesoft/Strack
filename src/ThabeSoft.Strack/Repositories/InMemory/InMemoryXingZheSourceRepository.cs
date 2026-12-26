using System.Collections.Concurrent;
using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.Repositories.InMemory;

internal sealed class InMemoryXingZheSourceRepository : IXingZheSourceRepository
{
    private readonly ConcurrentDictionary<(XingZheUserId, XingZheActivityId), XingZheSource> _xingzhe = [];

    public ValueTask<XingZheSource> GetOrCreate(
        XingZheUserId userId,
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default)
    {
        var key = (userId, activityId);
        if (_xingzhe.TryGetValue(key, out var source)) return ValueTask.FromResult(source);

        source = XingZheSource.Create(userId, activityId);
        _xingzhe[key] = source;

        return ValueTask.FromResult(source);
    }
}
