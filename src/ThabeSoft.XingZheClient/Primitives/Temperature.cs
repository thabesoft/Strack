using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;


/// <summary>
/// 温度
/// </summary>
public readonly record struct Temperature :
    IUnitValue<Temperature>,
    IAdditionOperators<Temperature, Temperature, Temperature>,
    IDivisionOperators<Temperature, double, Temperature>,
    IComparisonOperators<Temperature, Temperature, bool>, 
    IComparable<Temperature>
{
    public static Temperature MaxValue { get; } = new(double.MaxValue);
    public static Temperature MinValue { get; } = new(double.MinValue);
    public static Temperature Zero { get; } = new(0);


    private Temperature(double celsius) => Celsius = celsius;
    public static Temperature FromCelsius(double c) => new(c);
    public static Temperature FromFahrenheit(double f) => FromCelsius((f - 32) * 5 / 9);
    public static Temperature FromKelvin(double k) => FromCelsius(k - 273.15);


    /// <summary>
    /// 摄氏度
    /// </summary>
    public double Celsius { get; }
    /// <summary>
    /// 华氏度
    /// </summary>
    public double Fahrenheit => (Celsius * 9 / 5) + 32;
    /// <summary>
    /// 开尔文
    /// </summary>
    public double Kelvin => Celsius + 273.15;


    public int CompareTo(Temperature other) => Celsius.CompareTo(other.Celsius);
    public override string ToString() => $"{Celsius:0.##} °C";


    public static Temperature operator +(Temperature left, Temperature right) =>
        FromCelsius(left.Celsius + right.Celsius);
    public static Temperature operator /(Temperature left, double right) =>
        FromCelsius(left.Celsius / right);

    public static bool operator >(Temperature left, Temperature right) =>
        left.Celsius > right.Celsius;
    public static bool operator >=(Temperature left, Temperature right) =>
        left.Celsius >= right.Celsius;
    public static bool operator <(Temperature left, Temperature right) =>
        left.Celsius < right.Celsius;
    public static bool operator <=(Temperature left, Temperature right) =>
        left.Celsius <= right.Celsius;
}