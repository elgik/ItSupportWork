using System.Text.Json;

namespace Requests.Shared.Employee.Settings
{
    public class SaveEmployeeSettingsDto
    {
        public required string Scope { get; set; }

        public required string Key { get; set; }

        public JsonElement Value { get; set; }
    }
}
