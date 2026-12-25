using ThabeSoft.XingZheClient.Internals;

namespace ThabeSoft.XingZheClient.Users;


/// <summary>
/// 用户 Id
/// </summary>
public readonly record struct UserId
{
    private readonly long _value;
    private UserId(long value) => _value = value;

    public override string ToString() => $"UserId({_value})";


    public static implicit operator long(UserId id) => id._value;
    public static explicit operator UserId(long value) => new(value.NonNegative("用户Id 不可为负数"));
}