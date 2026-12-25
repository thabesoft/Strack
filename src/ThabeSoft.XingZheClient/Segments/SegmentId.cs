using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Segments;

/// <summary>
/// 赛段 Id
/// </summary>
public readonly record struct SegmentId
{
    private readonly long _value;
    private SegmentId(long value) => _value = value;

    public override string ToString() => $"SegmentId({_value})";


    public static implicit operator long(SegmentId id) => id._value;
    public static explicit operator SegmentId(long value) => new(value.NonNegative("赛段Id 不可为负数"));
}