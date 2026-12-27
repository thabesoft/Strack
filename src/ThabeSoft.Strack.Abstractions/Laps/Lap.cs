using ThabeSoft.Strack.Activities;

namespace ThabeSoft.Strack.Laps;


/// <summary>
/// 圈
/// </summary>
public sealed record class Lap
{
    private Lap(LapId id, ActivityId activityId)
    {
        Id = id;
        ActivityId = activityId;
    }
    public static Lap CreateTemplate(
        DateTimeOffset startTime,
        DateTimeOffset endTime)
    {
        return new(default, default)
        {
            StartTime = startTime,
            EndTime = endTime
        };
    }
    public static Lap Create(
        LapId id,
        ActivityId activityId,
        DateTimeOffset startTime,
        DateTimeOffset endTime)
    {
        return new
        (
            id.ThrowIfDefault("活动Id不可默认值"),
            activityId.ThrowIfDefault("来源Id不可为默认值")
        )
        {
            StartTime = startTime,
            EndTime = endTime
        };
    }


    /// <summary>
    /// Id
    /// </summary>
    public LapId Id { get; }
    /// <summary>
    /// 活动 Id
    /// </summary>
    public ActivityId ActivityId { get; }


    /// <summary>
    /// 开始时间
    /// </summary>
    public required DateTimeOffset StartTime
    {
        get; init;
    }

    /// <summary>
    /// 结束时间
    /// </summary>
    public required DateTimeOffset EndTime
    {
        get; init => field = value
            .ThrowIf(v => v >= StartTime, "结束时间不可早于开始时间");
    }
}