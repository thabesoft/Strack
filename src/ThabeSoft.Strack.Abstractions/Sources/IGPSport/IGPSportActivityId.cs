namespace ThabeSoft.Strack.Sources.IGPSport;


/// <summary>
/// 迹驰活动 Id
/// </summary>
public readonly record struct IGPSportActivityId
{
    private IGPSportActivityId(long value) => Value = value;
    public static IGPSportActivityId From(long value) =>
        new(value.ThrowIfNegative("迹驰活动Id 不可为负数"));

    public long Value { get; }

    public override string ToString() => $"IGPSportActivityId({Value})";
}