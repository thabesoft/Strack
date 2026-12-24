using System.Numerics;

namespace ThabeSoft.XingZheClient.Primitives;

public static class StatisticsExtensions
{

    extension<T>(Statistics<T> statistics) where T : struct,
        IUnitValue<T>,
        IDivisionOperators<T, double, T>,
        IAdditionOperators<T, T, T>,
        IComparisonOperators<T, T, bool>
    {
        public Statistics<T> WithValue(T value)
        {
            if (statistics.SampleCount == 0)
            {
                return new Statistics<T>()
                {
                    Avg = value,
                    Min = value,
                    Max = value,
                    Sum = value,
                    SampleCount = 1
                };
            }

            var min = value < statistics.Min ? value : statistics.Min;
            var max = value > statistics.Max ? value : statistics.Max;
            var total = statistics.Sum + value;
            var count = statistics.SampleCount + 1;

            return new Statistics<T>
            {
                Min = min,
                Max = max,
                Avg = total / count,
                Sum = total,
                SampleCount = count
            };
        }

        public Statistics<T> WithOptionalValue(T? value)
        {
            if (value is null) return statistics;
            return statistics.WithValue(value.Value);
        }
    }
}