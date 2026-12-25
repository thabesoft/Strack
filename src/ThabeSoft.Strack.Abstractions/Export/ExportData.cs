using System.Collections.Immutable;
using ThabeSoft.Strack.Activities;
using ThabeSoft.Strack.Laps;
using ThabeSoft.Strack.Samples;

namespace ThabeSoft.Strack.Export;


/// <summary>
/// 导出数据
/// </summary>
public sealed record class ExportData
{
    /// <summary>
    /// 活动
    /// </summary>
    public required Activity Activity { get; init; }

    /// <summary>
    /// 活动的全部采样点
    /// </summary>
    public ImmutableArray<Sample> Samples { get; init; } = [];

    /// <summary>
    /// 活动的圈
    /// </summary>
    public ImmutableArray<Lap> Laps { get; init; } = [];
}
