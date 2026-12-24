using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;


/// <summary>
/// 长度/距离
/// </summary>
public readonly record struct Length :
    IUnitValue<Length>,
    IAdditionOperators<Length, Length, Length>,
    IDivisionOperators<Length, double, Length>,
    IComparisonOperators<Length, Length, bool>,
    IComparable<Length>
{
    public static Length MaxValue { get; } = new(double.MaxValue);
    public static Length MinValue { get; } = new(double.MinValue);
    public static Length Zero { get; } = new(0);


    private Length(double m) => Meters = m;
    public static Length FromMeters(double m) => new(m);
    public static Length FromKilometers(double km) => FromMeters(km / 1000);


    /// <summary>
    /// 米
    /// </summary>
    public double Meters { get; }
    /// <summary>
    /// 千米
    /// </summary>
    public double Kilometers => Meters / 1000;


    public override string ToString() => $"{Meters:0.##} m";
    public int CompareTo(Length other) => Meters.CompareTo(other.Meters);



    public static Length operator +(Length left, Length right) =>
        FromMeters(left.Meters + right.Meters);
    public static Length operator /(Length left, double right) =>
        FromMeters(left.Meters / right);

    public static bool operator >(Length left, Length right) =>
        left.Meters > right.Meters;
    public static bool operator >=(Length left, Length right) =>
        left.Meters >= right.Meters;
    public static bool operator <(Length left, Length right) =>
       left.Meters < right.Meters;
    public static bool operator <=(Length left, Length right) =>
        left.Meters <= right.Meters;
}
