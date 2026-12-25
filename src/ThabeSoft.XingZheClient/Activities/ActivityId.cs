using ThabeSoft.Strack.Primitives;

namespace ThabeSoft.XingZheClient.Activities;

/// <summary>
/// 活动 Id
/// </summary>
public readonly record struct ActivityId
{
    private ActivityId(long value) => Value = value;
    public static ActivityId From(long value) => new(value.NonNegative("活动Id 不可为负数"));

    public long Value { get; }

    public override string ToString() => $"ActivityId({Value})";
}