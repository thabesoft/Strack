using ThabeSoft.XingZheClient.Http;
using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动请求
/// </summary>
public sealed record class ActivityQuery : IQueryParameters
{
    private ActivityQuery() { }
    public static ActivityQuery From(long activityId) =>
        new() { ActivityId = activityId };


    public required long ActivityId
    {
        get; init => field = value
            .NonNegative("活动Id不可为负数");
    }
    public bool IncludeSegments { get; init; } = true;
    public bool IncludeSlopes { get; init; } = true;
    public bool IncludePois { get; init; } = true;
    public bool IncludeLaps { get; init; } = true;


    public ActivityQuery ExcludeSegments() => this with { IncludeSegments = false };
    public ActivityQuery ExcludeSlopes() => this with { IncludeSlopes = false };
    public ActivityQuery ExcludePois() => this with { IncludePois = false };
    public ActivityQuery ExcludeLaps() => this with { IncludeLaps = false };



    public IEnumerable<KeyValuePair<string, string>> ToQueryParameters()
    {
        yield return KeyValuePair.Create("segments", ToString(IncludeSegments));
        yield return KeyValuePair.Create("slopes", ToString(IncludeSlopes));
        yield return KeyValuePair.Create("pois", ToString(IncludePois));
        yield return KeyValuePair.Create("laps", ToString(IncludeLaps));

        static string ToString(bool value) => value ? "true" : "";
    }
}