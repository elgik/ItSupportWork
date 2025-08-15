namespace Requests.Shared.UserGridSettings
{
    [Obsolete("Используй EmployeeSettings")]
    public class UserGridSettings
    {
        public int Id { get; private set; }

        public int EmployeeId { get; private set; }

        public string GridName { get; private set; }

        public string? SerializedDevExtremeState { get; set; }

        public bool IsAutoRefreshOn { get; set; }

#nullable disable
        private UserGridSettings() { }
#nullable enable

        public UserGridSettings(int employeeId, string gridName)
        {
            EmployeeId = employeeId;
            GridName = gridName;
        }
    }
}
