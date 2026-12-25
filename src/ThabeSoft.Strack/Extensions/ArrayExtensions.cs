namespace ThabeSoft.Strack.Extensions;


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
    }
}
