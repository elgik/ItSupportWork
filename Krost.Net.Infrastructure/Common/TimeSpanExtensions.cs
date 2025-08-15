namespace Krost.Net.Infrastructure.Common
{
    public static class TimeSpanExtensions
    {
        public static int GetRoundedMinutes(this TimeSpan timeSpan)
            => (int)double.Round(timeSpan.TotalMinutes);
    }
}
