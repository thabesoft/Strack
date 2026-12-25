using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Routes;


/// <summary>
/// 路书 Id
/// </summary>
public readonly record struct RouteId
{
    private readonly long _value;
    private RouteId(long value) => _value = value;

    public override string ToString() => $"RouteId({_value})";


    public static implicit operator long(RouteId id) => id._value;
    public static explicit operator RouteId(long value) => new(value.NonNegative("路书Id 不可为负数"));
}