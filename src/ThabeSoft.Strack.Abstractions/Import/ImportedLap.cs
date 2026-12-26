using ThabeSoft.Strack.Internals;

namespace ThabeSoft.Strack.Import;

/// <summary>
/// 导入的圈
/// </summary>
public sealed record class ImportedLap
{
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
