namespace ThabeSoft.XingZheClient.Primitives;


/// <summary>
/// 百分比
/// </summary>
public readonly record struct Percentage : IFormattable, IComparable<Percentage>
{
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

    public int CompareTo(Percentage other) => Value.CompareTo(other.Value);

    public override string ToString() => $"{Value:0.##}%";

    public string ToString(string? format, IFormatProvider? formatProvider)
        => $"{Value.ToString(format, formatProvider)}%";
}