using ThabeSoft.Strack.Internals;

namespace ThabeSoft.Strack.Sources.XingZhe;


/// <summary>
/// 用户 Id
/// </summary>
public readonly record struct XingZheUserId
{
    private XingZheUserId(long value) => Value = value;
    public static XingZheUserId From(long value) => new(value.NonNegative("行者用户Id 不可为负数"));


    public long Value { get; }
    public override string ToString() => $"XingZheUserId({Value})";
}