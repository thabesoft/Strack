using System.Collections.Immutable;

namespace ThabeSoft.XingZheClient.Activities;


/// <summary>
/// 活动采样点集合
/// </summary>
public sealed record class ActivitySampleCollection
{
    /// <summary>
    /// 采样点
    /// </summary>
    public required ImmutableArray<ActivitySample> Samples { get; init; }
    /// <summary>
    /// 统计信息
    /// </summary>
    public required ActivitySampleStatistics Statistics { get; init; }
}
