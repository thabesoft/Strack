using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;

/// <summary>
/// 频率
/// </summary>
public readonly record struct Frequency :
    IUnitValue<Frequency>,
    IAdditionOperators<Frequency, Frequency, Frequency>,
    IDivisionOperators<Frequency, double, Frequency>,
    IComparisonOperators<Frequency, Frequency, bool>,
    IComparable<Frequency>
{
    public static Frequency MaxValue { get; } = new(double.MaxValue);
    public static Frequency MinValue { get; } = new(double.MinValue);
    public static Frequency Zero { get; } = new(0);


    private Frequency(double perMinute) => PerMinute = perMinute;
    /// <summary>
    /// 分/次
    /// </summary
    public static Frequency FromPerMinute(double perMinute) => new(perMinute);
    /// <summary>
    /// 时/次
    /// </summary
    public static Frequency FromPerSecond(double perSecond) => FromPerMinute(perSecond * 60);


    /// <summary>
    /// 次/分
    /// </summary>
    public double PerMinute { get; }
    /// <summary>
    /// 次/秒
    /// </summary>
    public double PerSecond => PerMinute / 60;


    public int CompareTo(Frequency other) => PerMinute.CompareTo(other.PerMinute);
    public override string ToString() => $"{PerMinute:0.##} bpm";



    public static Frequency operator +(Frequency left, Frequency right) =>
        FromPerMinute(left.PerMinute + right.PerMinute);
    public static Frequency operator /(Frequency left, double right) =>
        FromPerMinute(left.PerMinute / right);

    public static bool operator >(Frequency left, Frequency right) =>
        left.PerMinute > right.PerMinute;
    public static bool operator >=(Frequency left, Frequency right) =>
        left.PerMinute >= right.PerMinute;
    public static bool operator <(Frequency left, Frequency right) =>
        left.PerMinute < right.PerMinute;
    public static bool operator <=(Frequency left, Frequency right) =>
        left.PerMinute <= right.PerMinute;
}