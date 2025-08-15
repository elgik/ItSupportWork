using Krost.Net.Infrastructure.Common;

namespace Requests.Shared.History
{
    public static class HistoryHelpers
    {
        public static string? Translate(object? value) => value switch
        {
            Enum e => e.GetDisplayName() ?? e.ToString(),
            bool b => b ? "Да" : "Нет",
            null => string.Empty,
            _ => value.ToString(),
        };

        public static (IEnumerable<T> Added, IEnumerable<T> Deleted) GetCollectionAddedDeletedDiff<T>(IEnumerable<T> previous, IEnumerable<T> current, Func<T, T, bool> equal)
        {
            var added = current.Where(cur => !previous.Any(prev => equal(cur, prev)));
            var deleted = previous.Where(prev => !current.Any(cur => equal(cur, prev)));

            return (added, deleted);
        }
    }
}
