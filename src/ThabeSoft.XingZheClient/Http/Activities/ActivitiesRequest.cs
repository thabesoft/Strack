using ThabeSoft.XingZheClient.Activities;

namespace ThabeSoft.XingZheClient.Http.Activities;


/// <summary>
/// 活动列表请求
/// </summary>
public readonly record struct ActivitiesRequest : IQueryParameters
{
    internal static ActivitiesRequest From(ActivitiesQuery query)
    {
        return new()
        {
            Offset = query.Skip,
            Limit = query.Take,
            Sport = (int?)query.ActivityType,
            Year = query.Year,
            Month = query.Month
        };
    }

    public static ActivitiesRequest From(int offset = 0, int limit = 16)
    {
        return new() { Offset = offset, Limit = limit };
    }



    public required int Offset { get; init; }
    public required int Limit { get; init; }
    public int? Sport { get; init; }
    public int? Year { get; init; }
    public int? Month { get; init; }


    public IEnumerable<KeyValuePair<string, string>> ToQueryParameters()
    {
        yield return KeyValuePair.Create("offset", Offset.ToString());
        yield return KeyValuePair.Create("limit", Limit.ToString());
        yield return KeyValuePair.Create("sport", Sport?.ToString() ?? "");
        yield return KeyValuePair.Create("year", Year?.ToString() ?? "");
        yield return KeyValuePair.Create("month", Month?.ToString() ?? "");
    }
}