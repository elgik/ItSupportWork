namespace Requests.Shared.FileStorage.Dto
{
    public class FileInfoForClientDto
    {
        public int FileId { get; set; }

        public required string FileName { get; set; }

        public int? TypeId { get; set; }
    }
}
