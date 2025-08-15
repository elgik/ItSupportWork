namespace Requests.Shared.Notifications.Dto
{
    public record class NotifyRequestEmailDto(string Subject, string Body)
    {
        public IEnumerable<NotifyRequestEmailAttachmentDto> Attachments { get; set; } = [];


        public NotifyRequestEmailDto((string Subject, string Body) email) : this(email.Subject, email.Body) { }
    }
}
