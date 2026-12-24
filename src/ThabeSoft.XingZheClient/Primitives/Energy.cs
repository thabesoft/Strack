using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;

/// <summary>
/// 能量
/// </summary>
public readonly record struct Energy :
    IUnitValue<Energy>,
    IAdditionOperators<Energy, Energy, Energy>,
    IDivisionOperators<Energy, double, Energy>,
    IComparisonOperators<Energy, Energy, bool>,
    IComparable<Energy>
{
    public static Energy Zero => FromKilocalories(0);
    public static Energy MaxValue => FromKilocalories(double.MaxValue);
    public static Energy MinValue => FromKilocalories(double.MinValue);



    private Energy(double kilocalories) => Kilocalories = kilocalories;

    public static Energy FromKilocalories(double kcal) => new(kcal);
    public static Energy FromCalories(double cal) => new(cal / 1000);
    public static Energy FromJoules(double joules) => new(joules / 4184);


    /// <summary> 千卡（kcal） </summary>
    public double Kilocalories { get; }
    /// <summary> 卡（cal） </summary>
    public double Calories => Kilocalories * 1000;
    /// <summary> 焦耳（J） </summary>
    public double Joules => Kilocalories * 4184;


    public int CompareTo(Energy other) => Kilocalories.CompareTo(other.Kilocalories);
    public override string ToString() => $"{Kilocalories:0.##} kcal";


    public static Energy operator +(Energy left, Energy right) =>
        FromKilocalories(left.Kilocalories + right.Kilocalories);
    public static Energy operator /(Energy left, double right) =>
        FromKilocalories(left.Kilocalories / right);
    public static bool operator >(Energy left, Energy right) =>
        left.Kilocalories > right.Kilocalories;
    public static bool operator >=(Energy left, Energy right) =>
        left.Kilocalories >= right.Kilocalories;
    public static bool operator <(Energy left, Energy right) =>
        left.Kilocalories < right.Kilocalories;
    public static bool operator <=(Energy left, Energy right) =>
        left.Kilocalories <= right.Kilocalories;
}