namespace Requests.Shared.Notifications.Dto
{
    public class NotifyRequestEmailAttachmentDto(string? fileName, string path)
    {
        public string FileName { get; init; } = fileName ?? Guid.NewGuid().ToString();

        public string Path { get; init; } = path;

        public byte[] Content { get; init; } = [];

        public NotifyRequestEmailAttachmentDto(string fileName, string path, byte[] content) : this(fileName, path)
        {
            Content = content;
        }
    }
}
