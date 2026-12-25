using System.Numerics;

namespace ThabeSoft.Strack.Primitives.Units;


/// <summary>
/// 功率
/// </summary>
public readonly record struct Power :
    IUnitValue<Power>,
    IAdditionOperators<Power, Power, Power>,
    IDivisionOperators<Power, double, Power>,
    IDivisionOperators<Power, Power, double>,
    IComparisonOperators<Power, Power, bool>,
    IComparable<Power>
{
    public static Power MaxValue { get; } = new(double.MaxValue);
    public static Power MinValue { get; } = new(double.MinValue);
    public static Power Zero { get; } = new(0);


    private Power(double watts) => Watts = watts;
    public static Power FromWatts(double watts) => new(watts);
    public static Power FromKilowatts(double kilowatts) => FromWatts(kilowatts * 1000);


    /// <summary>
    /// 瓦
    /// </summary>
    public double Watts { get; }
    /// <summary>
    /// 千瓦
    /// </summary>
    public double Kilowatts => Watts / 1000;



    public int CompareTo(Power other) => Watts.CompareTo(other.Watts);
    public override string ToString() => $"{Watts:0.##} W";


    public static Power operator +(Power left, Power right) =>
        FromWatts(left.Watts + right.Watts);
    public static Power operator /(Power left, double right) =>
        FromWatts(left.Watts / right);
    public static bool operator >(Power left, Power right) =>
        left.Watts > right.Watts;
    public static bool operator >=(Power left, Power right) =>
        left.Watts >= right.Watts;
    public static bool operator <(Power left, Power right) =>
        left.Watts < right.Watts;
    public static bool operator <=(Power left, Power right) =>
        left.Watts <= right.Watts;

    public static double operator /(Power left, Power right) =>
        left.Watts / right.Watts;
}
