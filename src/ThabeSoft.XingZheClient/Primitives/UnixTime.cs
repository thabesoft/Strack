namespace ThabeSoft.XingZheClient.Primitives;


public readonly record struct UnixTime
{
    private UnixTime(long value, UnixTimeType type)
    {
        Value = value;
        Type = type;
    }

    public static UnixTime From(long value)
    {
        return value switch
        {
            // 秒：约 2001-09-09 到 2286-11-20
            >= 1_000_000_000 and <= 9_999_999_999 => FromSeconds(value),

            // 毫秒：约 2001-09-09 到 2286-11-20
            >= 1_000_000_000_000 and <= 9_999_999_999_999 => FromMilliseconds(value),

            _ => throw new ArgumentOutOfRangeException(
                nameof(value),
                "无法自动判断 Unix 秒或毫秒，请使用 FromSeconds/FromMilliseconds。")
        };
    }
    public static UnixTime FromSeconds(long value)
    {
        if (value is < -62135596800 or > 253402300799)
            throw new ArgumentOutOfRangeException(nameof(value), "Unix seconds out of DateTimeOffset range.");

        return new(value, UnixTimeType.Seconds);
    }
    public static UnixTime FromMilliseconds(long value)
    {
        if (value is < -62135596800000 or > 253402300799000)
            throw new ArgumentOutOfRangeException(nameof(value), "Unix milliseconds out of DateTimeOffset range.");

        return new(value, UnixTimeType.Milliseconds);
    }


    public long Value { get; }
    public UnixTimeType Type { get; }


    public long ToSeconds() => Type == UnixTimeType.Seconds
        ? Value
        : Value / 1000;

    public long ToMilliseconds() => Type == UnixTimeType.Milliseconds
        ? Value
        : Value * 1000;

    public DateTimeOffset ToDateTimeOffset() => Type switch
    {
        UnixTimeType.Seconds => DateTimeOffset.FromUnixTimeSeconds(Value),
        UnixTimeType.Milliseconds => DateTimeOffset.FromUnixTimeMilliseconds(Value),
        _ => throw new ArgumentOutOfRangeException(nameof(Type))
    };

    public DateTimeOffset ToDateTimeOffset(TimeSpan offset) => ToDateTimeOffset()
        .ToOffset(offset);


    public override string ToString() => $"{Value} s";
}

public enum UnixTimeType
{
    Seconds,
    Milliseconds
}