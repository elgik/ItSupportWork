namespace Requests.Shared.FileStorage
{
    public interface IAttachmentRepository
    {
        Task CreateAsync(Attachment attachment);

        Task CreateManyAsync(IEnumerable<Attachment> attachments);

        void DeleteMany(IEnumerable<Attachment> ticketAttachment);

        Task<Attachment?> GetByIdAsync(int id);

        Task<IEnumerable<Attachment>> GetManyAsync(IEnumerable<int> ids);
    }
}
