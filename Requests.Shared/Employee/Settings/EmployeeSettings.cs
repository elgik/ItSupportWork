using Requests.Shared.Core;

namespace Requests.Shared.Employee.Settings
{
    public class EmployeeSettings : IEntity
    {
        public int Id { get; protected set; }

        public int EmployeeId { get; protected set; }

        public string Scope { get; protected set; }

        public string Key { get; protected set; }

        public string JsonValue { get; set; }

#nullable disable
        protected EmployeeSettings() { }
#nullable enable

        public EmployeeSettings(int employeeId, string scope, string key, string jsonValue)
        {            
            EmployeeId = employeeId;
            Scope = scope;
            Key = key;
            JsonValue = jsonValue;
        }
    }
}
