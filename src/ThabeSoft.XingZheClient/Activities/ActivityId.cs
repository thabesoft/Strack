using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Activities;

/// <summary>
/// 活动 Id
/// </summary>
public readonly record struct ActivityId
{
    private readonly long _value;
    private ActivityId(long value) => _value = value;

    public override string ToString() => $"ActivityId({_value})";


    public static implicit operator long(ActivityId id) => id._value;
    public static explicit operator ActivityId(long value) => new(value.NonNegative("活动Id 不可为负数"));
}