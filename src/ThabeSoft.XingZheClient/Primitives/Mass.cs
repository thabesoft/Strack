using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;

/// <summary>
/// 重量
/// </summary>
public readonly record struct Mass :
    IUnitValue<Mass>,
    IAdditionOperators<Mass, Mass, Mass>,
    IDivisionOperators<Mass, double, Mass>,
    IComparisonOperators<Mass, Mass, bool>,
    IComparable<Mass>
{
    public static Mass Zero => FromKilograms(0);
    public static Mass MaxValue => FromKilograms(double.MaxValue);
    public static Mass MinValue => FromKilograms(double.MinValue);


    private Mass(double kilograms) => Kilograms = kilograms;
    public static Mass FromKilograms(double kg) => new(kg);
    public static Mass FromGrams(double grams) => new(grams / 1000);


    /// <summary> 克（g） </summary>
    public double Grams => Kilograms * 1000;
    /// <summary> 千克（kg） </summary>
    public double Kilograms { get; }

    public int CompareTo(Mass other) => Kilograms.CompareTo(other.Kilograms);
    public override string ToString() => $"{Kilograms:0.##} kg";


    public static Mass operator +(Mass left, Mass right) =>
        FromKilograms(left.Kilograms + right.Kilograms);
    public static Mass operator /(Mass left, double right) =>
        FromKilograms(left.Kilograms / right);
    public static bool operator >(Mass left, Mass right) =>
        left.Kilograms > right.Kilograms;
    public static bool operator >=(Mass left, Mass right) =>
        left.Kilograms >= right.Kilograms;
    public static bool operator <(Mass left, Mass right) =>
        left.Kilograms < right.Kilograms;
    public static bool operator <=(Mass left, Mass right) =>
        left.Kilograms <= right.Kilograms;
}