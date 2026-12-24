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


    private Frequency(double perMinute) => BeatsPerMinute = perMinute;
    /// <summary>
    /// 分/次
    /// </summary
    public static Frequency FromBeatsPerMinute(double perMinute) => new(perMinute);
    /// <summary>
    /// 时/次
    /// </summary
    public static Frequency FromBeatsPerSecond(double perSecond) => FromBeatsPerMinute(perSecond * 60);


    /// <summary>
    /// 次/分
    /// </summary>
    public double BeatsPerMinute { get; }
    /// <summary>
    /// 次/秒
    /// </summary>
    public double BeatsPerSecond => BeatsPerMinute / 60;


    public int CompareTo(Frequency other) => BeatsPerMinute.CompareTo(other.BeatsPerMinute);
    public override string ToString() => $"{BeatsPerMinute:0.##} bpm";



    public static Frequency operator +(Frequency left, Frequency right) =>
        FromBeatsPerMinute(left.BeatsPerMinute + right.BeatsPerMinute);
    public static Frequency operator /(Frequency left, double right) =>
        FromBeatsPerMinute(left.BeatsPerMinute / right);

    public static bool operator >(Frequency left, Frequency right) =>
        left.BeatsPerMinute > right.BeatsPerMinute;
    public static bool operator >=(Frequency left, Frequency right) =>
        left.BeatsPerMinute >= right.BeatsPerMinute;
    public static bool operator <(Frequency left, Frequency right) =>
        left.BeatsPerMinute < right.BeatsPerMinute;
    public static bool operator <=(Frequency left, Frequency right) =>
        left.BeatsPerMinute <= right.BeatsPerMinute;
}