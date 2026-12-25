using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace ThabeSoft.Strack.Primitives.Units;


public static class UnitExtensions
{
    public static TimeSpan ToSeconds(this int value) => TimeSpan.FromSeconds(value);


    public static Temperature ToCelsius(this double value) => Temperature.FromCelsius(value);
    public static Frequency ToPerMinute(this double value) => Frequency.FromBeatsPerMinute(value);
    public static Length ToMeters(this double value) => Length.FromMeters(value);
    public static Speed ToMetersPerSecond(this double value) => Speed.FromMetersPerSecond(value);
    public static Speed ToMetersPerHour(this double value) => Speed.FromMetersPerHour(value);
    public static Power ToWatts(this double value) => Power.FromWatts(value);
    public static Percentage ToPercentage(this double value) => Percentage.FromValue(value);
    
    public static UnixTime ToUnixTimeMilliseconds(this double value) => UnixTime.FromMilliseconds((long)value);
    public static UnixTime ToUnixTimeSeconds(this double value) => UnixTime.FromSeconds((long)value);

    public static Energy ToCalories(this long value) => Energy.FromCalories(value);
    public static Mass ToKilograms(this double value) => Mass.FromKilograms(value);



    // T : IUnitValue<T>
    extension<T>(T param) where T :
        struct, IUnitValue<T>, IComparisonOperators<T, T, bool>
    {
        /// <summary>
        /// 非负数
        /// </summary
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T NonNegative(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param < T.Zero)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "不可为负数");

            return param;
        }
    }
}