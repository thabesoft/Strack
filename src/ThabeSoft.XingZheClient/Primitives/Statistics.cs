namespace ThabeSoft.XingZheClient.Primitives;


public readonly record struct Statistics<T> where T : notnull
{
    /// <summary>参与统计的样本数量</summary>
    public required int SampleCount { get; init; }

    /// <summary>最小值</summary>
    public required T Min { get; init; }
    /// <summary>最大值</summary>
    public required T Max { get; init; }
    /// <summary>平均值</summary>
    public required T Avg { get; init; }
    /// <summary>总值</summary>
    public required T Sum { get; init; }
}