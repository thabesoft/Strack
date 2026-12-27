using ThabeSoft.Strack.Sources;

namespace ThabeSoft.Strack.Activities;


/// <summary>
/// 活动
/// </summary>
public sealed record class Activity
{
    private Activity(ActivityId id, SourceId sourceId)
    {
        Id = id;
        SourceId = sourceId;
    }
    public static Activity CreateTemplate()
    {
        return new(default, default);
    }
    public static Activity Create(ActivityId id, SourceId sourceId)
    {
        return new
        (
            id.ThrowIfDefault("活动Id不可默认值"),
            sourceId.ThrowIfDefault("来源Id不可为默认值")
        );
    }



    /// <summary>
    /// Id
    /// </summary>
    public ActivityId Id { get; }
    /// <summary>
    /// 来源 Id
    /// </summary>
    public SourceId SourceId { get; }


    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; init; } = string.Empty;
    /// <summary>
    /// 类型
    /// </summary>
    public ActivityType Type { get; init; }


    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
}