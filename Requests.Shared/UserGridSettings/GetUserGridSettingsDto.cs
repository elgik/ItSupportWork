namespace Requests.Shared.UserGridSettings
{
    public class GetUserGridSettingsDto
    {
        public string? Name { get; set; }

        public string? State { get; set; }

        public bool? IsAutoRefreshOn { get; set; }
    }
}
