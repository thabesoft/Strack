using ThabeSoft.XingZheClient.Http;
using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动列表请求
/// </summary>
public sealed record class ActivitiesQuery : IQueryParameters
{
    private const int DefaultSkip = 0;
    private const int DefaultTake = 16;


    private ActivitiesQuery() { }
    public static ActivitiesQuery From(int skip = DefaultSkip, int take = DefaultTake) => new()
    {
        Skip = skip,
        Take = take
    };


    public required int Skip
    {
        get; init => field = value
            .NonNegative("起始数量不可为负数");
    }
    public required int Take
    {
        get; init => field = value
            .Positive("获取数量不可为负数");
    }
    public ActivityType? Sport
    {
        get; init => field = value
            ?.Defined($"不支持的的活动类型: {value}");
    }
    public int? Year
    {
        get; init => field = value
            ?.NonNegative("年份不可为负数");
    }
    public int? Month
    {
        get; init => field = value
            ?.InRange(1, 12, $"月份范围只能在[1~12], 当前: {value}");
    }


    /// <summary>
    /// 基于当前偏移和数量, 调整到下一页
    /// </summary>
    public ActivitiesQuery NextPage() => this with { Skip = Skip + Take };

    /// <summary>
    /// 基于当前数量, 跳转到某一页
    /// </summary>
    /// <param name="index">页数索引, 从0开始</param>
    public ActivitiesQuery Page(int index)
    {
        index.NonNegative("页数不可为负数");
        return this with { Skip = index * Take };
    }


    public ActivitiesQuery Cycling() => this with { Sport = ActivityType.Cycling };
    public ActivitiesQuery Hiking() => this with { Sport = ActivityType.Hiking };



    public IEnumerable<KeyValuePair<string, string>> ToQueryParameters()
    {
        yield return KeyValuePair.Create("offset", Skip.ToString());
        yield return KeyValuePair.Create("limit", Take.ToString());
        yield return KeyValuePair.Create("sport", ((int?)Sport).ToString() ?? string.Empty);
        yield return KeyValuePair.Create("year", Year.ToString() ?? string.Empty);
        yield return KeyValuePair.Create("month", Month.ToString() ?? string.Empty);
    }
}