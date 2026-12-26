using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Activities;


/// <summary>
/// 活动
/// </summary>
public sealed record class Activity
{
    /// <summary>
    /// Id
    /// </summary>
    public required ActivityId Id { get; init; }
    /// <summary>
    /// 来源 Id
    /// </summary>
    public required SourceId SourceId { get; init; }


    /// <summary>
    /// 标题
    /// </summary>
    public required string Title { get; init; }
    /// <summary>
    /// 类型
    /// </summary>
    public ActivityType Type { get; init; }


    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
}