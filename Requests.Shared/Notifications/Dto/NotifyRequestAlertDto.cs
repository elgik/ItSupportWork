namespace Requests.Shared.Notifications.Dto
{
    public record class NotifyRequestAlertDto(string BodyText)
    {
        public string? HeaderText { get; set; }

        public int? SvgId { get; set; }

        public bool IsWithoutClosing { get; set; }

        public string? BackgroundColorInHex { get; set; }

        public string? HeaderColorInHex { get; set; }

        public DateTime? ShowUntil { get; set; }

        public IEnumerable<(string Text, string Url)> Buttons { get; set; } = [];
    }
}
