using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Activities;


public readonly record struct ActivityQuery
{
    public required long ActivityId { get; init; }
    public bool IncludeSegments { get; init; }
    public bool IncludeSlopes { get; init; }
    public bool IncludePois { get; init; }
    public bool IncludeLaps { get; init; }


    public static ActivityQuery For(long activityId)
    {
        activityId.Positive("活动Id不可为负数");

        return new()
        {
            ActivityId = activityId,
            IncludeLaps = true,
            IncludePois = true,
            IncludeSegments = true,
            IncludeSlopes = true
        };
    }

    public ActivityQuery ExcludeSegments() => this with { IncludeSegments = false };
    public ActivityQuery ExcludeSlopes() => this with { IncludeSlopes = false };
    public ActivityQuery ExcludePois() => this with { IncludePois = false };
    public ActivityQuery ExcludeLaps() => this with { IncludeLaps = false };
}