namespace Requests.Shared.UserGridSettings
{
    public class SaveUserGridSettingsDto
    {
        public required string GridName { get; set; }

        public string? SerializedState { get; set; }

        public bool? IsAutoRefreshOn { get; set; }
    }
}
