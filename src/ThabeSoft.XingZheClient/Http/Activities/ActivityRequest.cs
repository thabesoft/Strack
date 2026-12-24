using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Http.Activities;


/// <summary>
/// 活动请求
/// </summary>
public readonly record struct ActivityRequest : IQueryParameters
{
    public static ActivityRequest For(long activityId)
    {
        return new()
        {
            ActivityId = activityId,
            IncludeLaps = true,
            IncludePois = true,
            IncludeSegments = true,
            IncludeSlopes = true
        };
    }


    public required long ActivityId { get; init => field = value.Positive(); }
    public required bool IncludeSegments { get; init; }
    public required bool IncludeSlopes { get; init; }
    public required bool IncludePois { get; init; }
    public required bool IncludeLaps { get; init; }


    public ActivityRequest ExcludeSegments() => this with { IncludeSegments = false };
    public ActivityRequest ExcludeSlopes() => this with { IncludeSlopes = false };
    public ActivityRequest ExcludePois() => this with { IncludePois = false };
    public ActivityRequest ExcludeLaps() => this with { IncludeLaps = false };



    public IEnumerable<KeyValuePair<string, string>> ToQueryParameters()
    {
        yield return KeyValuePair.Create("segments", ToString(IncludeSegments));
        yield return KeyValuePair.Create("slopes", ToString(IncludeSlopes));
        yield return KeyValuePair.Create("pois", ToString(IncludePois));
        yield return KeyValuePair.Create("laps", ToString(IncludeLaps));

        static string ToString(bool value) => value ? "true" : "";
    }
}