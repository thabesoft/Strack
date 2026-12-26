using System.Numerics;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack.Units;


/// <summary>
/// 速度
/// </summary>
public readonly record struct Speed :
    IUnitValue<Speed>,
    IAdditionOperators<Speed, Speed, Speed>,
    IDivisionOperators<Speed, double, Speed>,
    IComparisonOperators<Speed, Speed, bool>,
    IComparable<Speed>
{
    public static Speed MaxValue { get; } = new(double.MaxValue);
    public static Speed MinValue { get; } = new(double.MinValue);
    public static Speed Zero { get; } = new(0);


    private Speed(double metersPerSecond) => MetersPerSecond = metersPerSecond;
    public static Speed FromMetersPerSecond(double value) => new(value);
    public static Speed FromMetersPerHour(double value) => FromMetersPerSecond(value / 3600);
    public static Speed FromKilometersPerHour(double value) => FromMetersPerSecond(value / 3.6);


    /// <summary>
    /// 米/秒
    /// </summary>
    public double MetersPerSecond { get; }
    /// <summary>
    /// 米/时
    /// </summary>
    public double MetersPerHour => MetersPerSecond * 3600;
    /// <summary>
    /// 千米/时
    /// </summary>
    public double KilometersPerHour => MetersPerSecond * 3.6;


    public override string ToString() => $"{MetersPerSecond:F2} m/s";
    public int CompareTo(Speed other) => MetersPerSecond.CompareTo(other.MetersPerSecond);


    public static Speed operator +(Speed left, Speed right) =>
        FromMetersPerSecond(left.MetersPerSecond + right.MetersPerSecond);
    public static Speed operator /(Speed left, double right) =>
        FromMetersPerSecond(left.MetersPerSecond / right);

    public static bool operator >(Speed left, Speed right) =>
        left.MetersPerSecond > right.MetersPerSecond;
    public static bool operator >=(Speed left, Speed right) =>
        left.MetersPerSecond >= right.MetersPerSecond;
    public static bool operator <(Speed left, Speed right) =>
       left.MetersPerSecond < right.MetersPerSecond;
    public static bool operator <=(Speed left, Speed right) =>
        left.MetersPerSecond <= right.MetersPerSecond;
}