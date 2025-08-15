namespace Requests.Shared.FileStorage.Dto
{
    public class AttachmentChangeDto
    {
        public int? FileId { get; set; }

        public string? ContentBase64 { get; set; }

        public string? FileName { get; set; }

        public bool IsDeleted { get; set; }

        public string? Commentary { get; set; }

        public int? TypeId { get; set; }

        public Stream? FileStream { get; set; }
    }
}
