using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.Samples;


/// <summary>
/// 采样
/// </summary>
public sealed record class Sample
{
    private Sample(SampleId id, ActivityId activityId)
    {
        Id = id;
        ActivityId = activityId;
    }
    public static Sample CreateTemplate(DateTimeOffset timestamp)
    {
        return new(default, default)
        {
            Timestamp = timestamp
        };
    }
    public static Sample Create(
        SampleId id,
        ActivityId activityId,
        DateTimeOffset timestamp)
    {
        return new
        (
            id.ThrowIfDefault("活动Id不可默认值"),
            activityId.ThrowIfDefault("来源Id不可为默认值")
        )
        {
            Timestamp = timestamp
        };
    }


    /// <summary>
    /// Id
    /// </summary>
    public SampleId Id { get; }
    /// <summary>
    /// 活动 Id
    /// </summary>
    public ActivityId ActivityId { get; }


    /// <summary>
    /// 时间
    /// </summary>
    public required DateTimeOffset Timestamp { get; init; }


    /// <summary>
    /// 位置
    /// </summary>
    public GeoCoordinate? Location { get; init; }

    /// <summary>
    /// 海拔
    /// </summary>
    public Length? Altitude { get; init; }

    /// <summary>
    /// 温度
    /// </summary>
    public Temperature? Temperature { get; init; }


    /// <summary>
    /// 速度
    /// </summary>
    public Speed? Speed
    {
        get; init => field = value
            ?.ThrowIfNegative("速度不可为负数");
    }
    /// <summary>
    /// 距离
    /// </summary>
    public Length? Distance
    {
        get; init => field = value
            ?.ThrowIfNegative("距离不可为负数");
    }
    /// <summary>
    /// 心率
    /// </summary>
    public Frequency? Heartrate
    {
        get; init => field = value
            ?.ThrowIfNegative("心率不可为负数");
    }
    /// <summary>
    /// 踏频
    /// </summary>
    public Frequency? Cadence
    {
        get; init => field = value
            ?.ThrowIfNegative("踏频不可为负数");
    }
    /// <summary>
    /// 功率
    /// </summary>
    public Power? Power
    {
        get; init => field = value
            ?.ThrowIfNegative("功率不可为负数");
    }
}