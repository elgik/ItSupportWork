namespace Requests.Shared.Employee.Settings
{
    public class GetEmployeeSettingsDto
    {
        public required string Scope { get; set; }

        public required string Key { get; set; }

        public required string JsonValue { get; set; }
    }
}
