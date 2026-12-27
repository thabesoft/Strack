namespace ThabeSoft.Strack.Sources.XingZhe;

/// <summary>
/// 行者活动 Id
/// </summary>
public readonly record struct XingZheActivityId
{
    private XingZheActivityId(long value) => Value = value;
    public static XingZheActivityId From(long value) =>
        new(value.ThrowIfNegative("行者活动Id 不可为负数"));


    public long Value { get; }

    public override string ToString() => $"XingZheActivityId({Value})";
}