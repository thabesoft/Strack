using System.Numerics;

namespace ThabeSoft.Strack.Primitives.Units;


/// <summary>
/// 百分比
/// </summary>
public readonly record struct Percentage :
    IUnitValue<Percentage>,
    IAdditionOperators<Percentage, Percentage, Percentage>,
    ISubtractionOperators<Percentage, Percentage, Percentage>,
    IDivisionOperators<Percentage, double, Percentage>,
    IComparisonOperators<Percentage, Percentage, bool>,
    IComparable<Percentage>
{
    public static Percentage MaxValue { get; } = new(double.MaxValue);
    public static Percentage MinValue { get; } = new(double.MinValue);
    public static Percentage Zero { get; } = new(0);
    public static Percentage OneHundred { get; } = new(100);


    private Percentage(double value) => Value = value;

    public static Percentage FromValue(double value) => new(value);
    public static Percentage FromRatio(double ratio) => new(ratio * 100);


    /// <summary>
    /// 百分比数值（0–100）
    /// </summary>
    public double Value { get; }

    /// <summary>
    /// 比例（0–1）
    /// </summary>
    public double Ratio => Value / 100;


    public override string ToString() => $"{Value:F2}%";
    public int CompareTo(Percentage other) => Value.CompareTo(other.Value);


    public static Percentage operator +(Percentage left, Percentage right) =>
        FromValue(left.Value + right.Value);
    public static Percentage operator -(Percentage left, Percentage right) =>
        FromValue(left.Value - right.Value);
    public static Percentage operator /(Percentage left, double right) =>
        FromValue(left.Value / right);

    public static bool operator >(Percentage left, Percentage right) =>
        left.Value > right.Value;
    public static bool operator >=(Percentage left, Percentage right) =>
        left.Value >= right.Value;
    public static bool operator <(Percentage left, Percentage right) =>
        left.Value < right.Value;
    public static bool operator <=(Percentage left, Percentage right) =>
        left.Value <= right.Value;
}