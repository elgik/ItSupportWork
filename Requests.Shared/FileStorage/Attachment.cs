using Requests.Shared.Audit;

namespace Requests.Shared.FileStorage
{
    // TODO: тоже переделать на интерфейс?
    public class Attachment : IHasCreateAudit
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Path { get; set; }

        public string? Commentary { get; set; }

        public int? TypeId { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        public bool IsDeletedFromStorage { get; private set; }

        private Attachment() { }

        public Attachment(string path, string name)
        {
            Path = path;
            Name = name;
        }

        public Attachment(string path, string name, string? commentary, int? typeId)
            : this(path, name)
        {
            Commentary = commentary;
            TypeId = typeId;
        }
    }
}
