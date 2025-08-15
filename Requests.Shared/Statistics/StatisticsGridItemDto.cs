namespace Requests.Shared.Statistics
{
    public class StatisticsGridItemDto
    {
        public int EmployeeId { get; set; }

        public required string EmployeeName { get; set; }

        public IEnumerable<StatisticsGridItemGroupDto> GroupTotals { get; set; } = [];

        public double Total { get; set; }
    }

    public record StatisticsGridItemGroupDto(int Key, double Total);
}
