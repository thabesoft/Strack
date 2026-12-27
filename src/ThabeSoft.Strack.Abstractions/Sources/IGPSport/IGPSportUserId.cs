namespace ThabeSoft.Strack.Sources.IGPSport;


/// <summary>
/// 迹驰用户 Id
/// </summary>
public readonly record struct IGPSportUserId
{
    private IGPSportUserId(long value) => Value = value;
    public static IGPSportUserId From(long value) =>
        new(value.ThrowIfNegative("迹驰用户 Id 不可为负数"));


    public long Value { get; }

    public override string ToString() => $"IGPSportUserId({Value})";
}