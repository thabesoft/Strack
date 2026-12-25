using ThabeSoft.Strack.Primitives;

namespace ThabeSoft.XingZheClient.Users;


/// <summary>
/// 用户 Id
/// </summary>
public readonly record struct UserId
{
    private UserId(long value) => Value = value;
    public static UserId From(long value) => new(value.NonNegative("用户Id 不可为负数"));


    public long Value { get; }
    public override string ToString() => $"UserId({Value})";
}