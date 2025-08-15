namespace Requests.Shared
{
    [Obsolete]
    public record BaseGridFilterDto(DateTime PeriodStart, DateTime PeriodEnd, bool? WithArchived = null);
}
