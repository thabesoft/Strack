namespace ThabeSoft.Strack.XingZhe;

internal sealed class XingZheSourceRepository : IXingZheSourceRepository
{
    private readonly Dictionary<(XingZheUserId, XingZheActivityId), XingZheSource> _xingzhe = [];

    public ValueTask<XingZheSource> GetAsync(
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
