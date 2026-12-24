using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;


public static class UnitExtensions
{
    public static TimeSpan ToSeconds(this int value) => TimeSpan.FromSeconds(value);


    public static Temperature ToCelsius(this double value) => Temperature.FromCelsius(value);
    public static Frequency ToPerMinute(this double value) => Frequency.FromPerMinute(value);
    public static Length ToMeters(this double value) => Length.FromMeters(value);
    public static Speed ToMetersPerSecond(this double value) => Speed.FromMetersPerSecond(value);
    public static Speed ToMetersPerHour(this double value) => Speed.FromMetersPerHour(value);
    public static Power ToWatts(this double value) => Power.FromWatts(value);
    public static Percentage ToPercentage(this double value) => Percentage.FromValue(value);
    public static UnixTime ToUnixTime(this long value) => UnixTime.From(value);
    public static UnixTime ToUnixTime(this double value) => ToUnixTime((long)value);

    public static Energy ToCalories(this long value) => Energy.FromCalories(value);
    public static Mass ToKilograms(this double value) => Mass.FromKilograms(value);


    public static TUnit? PositiveOrNull<TUnit>(this TUnit unit)
        where TUnit : struct, IUnitValue<TUnit>, IComparisonOperators<TUnit, TUnit, bool>
    {
        if (unit <= TUnit.Zero) return null;
        return unit;
    }
}