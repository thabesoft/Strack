using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.XingZhe;


public sealed record class XingZheSource : Source
{
    public required XingZheUserId UserId { get; init; }
    public required XingZheActivityId ActivityId { get; init; }


    public static XingZheSource Create(XingZheUserId userId, XingZheActivityId activityId)
    {
        return new()
        {
            Id = SourceId.Create(),
            Type = SourceType.XingZhe,
            ActivityId = activityId,
            UserId = userId
        };
    }
}