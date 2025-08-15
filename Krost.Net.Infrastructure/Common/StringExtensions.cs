namespace Krost.Net.Infrastructure.Common
{
    public static class StringExtensions
    {
        /// <summary>
        /// Добавляет окончание в конец строки.
        /// </summary>
        /// <param name="text">изначальная строка</param>
        /// <param name="ending">окончание</param>
        /// <returns>Если строка равна null, возвращает null. В противном случае возвращает строку с окончанием</returns>
        public static string? EnsureEndsWith(this string text, string ending)
            => text == null || text.EndsWith(ending) ? text : text + ending;

        /// <summary>
        /// Делает первый символ в строке "заглавным"
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string? CapitalizeFirstLetter(this string text) => text switch
        {
            null => text,
            { Length: 0 } => text,
            _ => string.Concat(text[0].ToString().ToUpper(), text.AsSpan(1))
        };

        public static string JoinNotNull(string separator, params string?[] args)
            => string.Join(separator, args.Where(s => s != null));
    }
}
