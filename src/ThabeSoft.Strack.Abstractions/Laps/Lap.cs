using ThabeSoft.Strack.Primitives;
using ThabeSoft.Strack.Activities;

namespace ThabeSoft.Strack.Laps;


/// <summary>
/// 圈
/// </summary>
public sealed class Lap
{
    /// <summary>
    /// Id
    /// </summary>
    public required LapId Id { get; init; }
    /// <summary>
    /// 活动 Id
    /// </summary>
    public required ActivityId ActivityId { get; init; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public required DateTimeOffset StartTime
    {
        get; init => field = value.NotDefault("开始时间不可为默认值");
    }

    /// <summary>
    /// 结束时间
    /// </summary>
    public required DateTimeOffset EndTime
    {
        get; init => field = value.NotDefault("结束时间不可为默认值")
            .Must(v => v >= StartTime, "结束时间不可早于开始时间");
    }
}