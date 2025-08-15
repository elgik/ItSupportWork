namespace Requests.Shared.Statistics
{
    public class StatisticsGridFilterDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public StatisticsGridValueTypeEnum ReportTypeId { get; set; }
        public StatisticsGridGroupingTypeEnum GroupingTypeId { get; set; }
    }
}
