using ThabeSoft.XingZheClient.Primitives;

namespace ThabeSoft.XingZheClient.Activities;

/// <summary>
/// 活动采样点统计信息
/// </summary>
public sealed record class ActivitySampleStatistics
{
    /// <summary> 总距离 </summary>
    public required Length? TotalDistance { get; init; }


    /// <summary> 速度 </summary>
    public required Statistics<Speed> Speed { get; init; }
    /// <summary> 移动速度 </summary>
    public required Statistics<Speed> ActiveSpeed { get; init; }


    /// <summary> 踏频 </summary>
    public required Statistics<Frequency> Cadence { get; init; }
    /// <summary> 移动踏频 </summary>
    public required Statistics<Frequency> ActiveCadence { get; init; }


    /// <summary> 心率 </summary>
    public required Statistics<Frequency> Heartrate { get; init; }
    /// <summary> 移动心率 </summary>
    public required Statistics<Frequency> ActiveHeartrate { get; init; }


    /// <summary> 功率 </summary>
    public required Statistics<Power> Power { get; init; }
    /// <summary> 移动功率 </summary>
    public required Statistics<Power> ActivePower { get; init; }
}