namespace Krost.Net.Infrastructure.Common
{
    public static class EnumerableExtensions
    {
        public static IEnumerable<(T? Previous, T Current)> ToPreviousCurrentTuples<T>(this IEnumerable<T> values)
            where T : class
        {
            using var iterator = values.GetEnumerator();
            T? previous = null;
            while (iterator.MoveNext())
            {
                yield return (previous, iterator.Current);
                previous = iterator.Current;
            }
        }
    }
}
