using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动列表查询
/// </summary>
public readonly record struct ActivitiesQuery
{
    private const int DefaultSkip = 0;
    private const int DefaultTake = 16;


    public static ActivitiesQuery For(int skip = DefaultSkip, int take = DefaultTake) => new()
    {
        Skip = skip,
        Take = take
    };


    public required int Skip { get; init => field = value.NonNegative(); }
    public required int Take { get; init => field = value.Positive(); }
    public ActivityType? ActivityType { get; init => field = value.HasValue ? value.Value.Defined() : value; }
    public int? Year { get; init => field = value.HasValue ? value.Value.NonNegative() : value; }
    public int? Month { get; init => field = value.HasValue ? value.Value.InRange(1, 12) : value; }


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
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(index);
        return this with { Skip = index * Take };
    }


    public ActivitiesQuery Cycling() => this with { ActivityType = Activities.ActivityType.Cycling };
    public ActivitiesQuery Hiking() => this with { ActivityType = Activities.ActivityType.Hiking };
}