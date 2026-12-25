using System.Numerics;
using ThabeSoft.Strack.Primitives.Units;

namespace ThabeSoft.Strack.Primitives.Units;


/// <summary>
/// 坡度
/// </summary>
public readonly record struct Grade :
    IUnitValue<Grade>,
    IAdditionOperators<Grade, Grade, Grade>,
    IDivisionOperators<Grade, double, Grade>,
    IComparisonOperators<Grade, Grade, bool>,
    IComparable<Grade>
{
    public static Grade MaxValue { get; } = new(Percentage.MaxValue);
    public static Grade MinValue { get; } = new(Percentage.MinValue);
    public static Grade Zero { get; } = new(Percentage.Zero);


    private Grade(Percentage percentage) => Percentage = percentage;

    /// <summary>
    /// 从百分比坡度创建（例如 5 表示 5%）
    /// </summary>
    public static Grade From(Percentage percentage) => new(percentage);

    /// <summary>
    /// 从角度创建（单位：度）
    /// </summary>
    public static Grade From(Angle angle) => From(Percentage.FromValue(Math.Tan(angle.Radians) * 100.0));


    /// <summary>
    /// 坡度
    /// </summary>
    public Percentage Percentage { get; }

    /// <summary>
    /// 角度
    /// </summary>
    public Angle Angle => Angle.FromRadians(Math.Atan(Percentage.Ratio));



    public override string ToString() => $"{Percentage} {Angle}";
    public int CompareTo(Grade other) => Percentage.CompareTo(other.Percentage);


    public static Grade operator +(Grade left, Grade right) =>
        From(left.Percentage + right.Percentage);
    public static Grade operator /(Grade left, double right) =>
        From(left.Percentage / right);

    public static bool operator >(Grade left, Grade right) =>
        left.Percentage > right.Percentage;
    public static bool operator >=(Grade left, Grade right) =>
        left.Percentage >= right.Percentage;
    public static bool operator <(Grade left, Grade right) =>
        left.Percentage < right.Percentage;
    public static bool operator <=(Grade left, Grade right) =>
        left.Percentage <= right.Percentage;
}