namespace ThabeSoft.Strack.XingZhe;


public interface IXingZheSourceRepository
{
    ValueTask<XingZheSource> GetAsync(
        XingZheUserId userId,
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default);
}