namespace Requests.Shared.Employee
{
    public class EmployeeInfoForClientDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? OrganizationCode { get; set; }

        public string? FullName { get; set; }

        public string? Position { get; set; }

        public bool IsCurrentlyWorking { get; set; }
    }
}
