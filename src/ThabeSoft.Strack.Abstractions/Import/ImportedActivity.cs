using ThabeSoft.Strack.Activities;

namespace ThabeSoft.Strack.Import;

/// <summary>
/// 导入的活动
/// </summary>
public sealed record class ImportedActivity
{
    /// <summary>
    /// 来源
    /// </summary>
    public required IImportSource Source { get; init; }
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
