using ThabeSoft.Strack.Primitives.Units;
using ThabeSoft.Strack.Activities;

namespace ThabeSoft.Strack.Samples;


/// <summary>
/// 采样
/// </summary>
public sealed record class Sample
{
    /// <summary>
    /// Id
    /// </summary>
    public required SampleId Id { get; init; }
    /// <summary>
    /// 活动 Id
    /// </summary>
    public required ActivityId ActivityId { get; init; }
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
            ?.NonNegative("速度不可为负数");
    }
    /// <summary>
    /// 距离
    /// </summary>
    public Length? Distance
    {
        get; init => field = value
            ?.NonNegative("距离不可为负数");
    }
    /// <summary>
    /// 心率
    /// </summary>
    public Frequency? Heartrate
    {
        get; init => field = value
            ?.NonNegative("心率不可为负数");
    }
    /// <summary>
    /// 踏频
    /// </summary>
    public Frequency? Cadence
    {
        get; init => field = value
            ?.NonNegative("踏频不可为负数");
    }
    /// <summary>
    /// 功率
    /// </summary>
    public Power? Power
    {
        get; init => field = value
            ?.NonNegative("功率不可为负数");
    }
}