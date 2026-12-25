using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Medals;

/// <summary>
/// 勋章 Id
/// </summary>
public readonly record struct MedalId
{
    private readonly long _value;
    private MedalId(long value) => _value = value;

    public override string ToString() => $"MedalId({_value})";


    public static implicit operator long(MedalId id) => id._value;
    public static explicit operator MedalId(long value) => new(value.NonNegative("勋章Id 不可为负数"));
}