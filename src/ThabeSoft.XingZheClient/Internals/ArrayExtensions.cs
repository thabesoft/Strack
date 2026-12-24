namespace ThabeSoft.XingZheClient.Internals;

internal static class ArrayExtensions
{
    extension<T>(IReadOnlyList<T> values) where T : struct
    {
        public T? ElementAtOrNull(int index)
        {
            if (values is null || (uint)index >= (uint)values.Count)
                return default;

            return values[index];
        }


        [Obsolete]
        public bool TryGetValue(int index, out T value)
        {
            if (values is null || (uint)index >= (uint)values.Count)
            {
                value = default!;
                return false;
            }

            value = values[index];
            return true;
        }

        [Obsolete]
        public TResult ConvertAtOrDefault<TResult>(int index, Func<T, TResult> selector, TResult @default)
        {
            if (values.TryGetValue(index, out var value))
            {
                return selector(value);
            }

            return @default;
        }
    }
}
