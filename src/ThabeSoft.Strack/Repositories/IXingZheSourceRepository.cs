using ThabeSoft.Strack.Sources.XingZhe;

namespace ThabeSoft.Strack.Repositories;


internal interface IXingZheSourceRepository
{
    ValueTask<XingZheSource> GetOrCreate(
        XingZheUserId userId,
        XingZheActivityId activityId,
        CancellationToken cancellationToken = default);
}