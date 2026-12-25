using System.Numerics;
using ThabeSoft.Strack.Primitives.Units;

namespace ThabeSoft.Strack.Primitives.Units;

/// <summary>
/// 角度
/// </summary>
public readonly record struct Angle :
    IUnitValue<Angle>,
    IAdditionOperators<Angle, Angle, Angle>,
    ISubtractionOperators<Angle, Angle, Angle>,
    IDivisionOperators<Angle, double, Angle>,
    IComparisonOperators<Angle, Angle, bool>,
    IComparable<Angle>
{
    public static Angle MaxValue { get; } = new(double.MaxValue);
    public static Angle MinValue { get; } = new(double.MinValue);
    public static Angle Zero { get; } = new(0);


    private Angle(double degrees) => Degrees = degrees;

    /// <summary>
    /// 从角度创建（单位：度）
    /// </summary>
    public static Angle FromDegrees(double degrees) => new(degrees);
    /// <summary>
    /// 从弧度创建
    /// </summary>
    public static Angle FromRadians(double radians) => FromDegrees(radians * 180.0 / Math.PI);


    /// <summary>
    /// 角度（度）
    /// </summary>
    public double Degrees { get; }
    /// <summary>
    /// 弧度
    /// </summary>
    public double Radians => Degrees * Math.PI / 180.0;


    public override string ToString() => $"{Degrees:F2}° ({Radians:F4} rad)";
    public int CompareTo(Angle other) => Degrees.CompareTo(other.Degrees);


    public static Angle operator +(Angle left, Angle right) =>
        FromDegrees(left.Degrees + right.Degrees);
    public static Angle operator -(Angle left, Angle right) =>
        FromDegrees(left.Degrees - right.Degrees);
    public static Angle operator /(Angle left, double right) =>
        FromDegrees(left.Degrees / right);

    public static bool operator >(Angle left, Angle right) =>
        left.Degrees > right.Degrees;
    public static bool operator >=(Angle left, Angle right) =>
        left.Degrees >= right.Degrees;
    public static bool operator <(Angle left, Angle right) =>
        left.Degrees < right.Degrees;
    public static bool operator <=(Angle left, Angle right) =>
        left.Degrees <= right.Degrees;
}