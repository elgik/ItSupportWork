using Requests.Shared.FileStorage.Dto;

namespace Requests.Shared.FileStorage
{
    public interface IAttachmentService<TAttachmentRepository>
        where TAttachmentRepository : IAttachmentRepository
    {
        Task<Attachment> CreateAsync(AttachmentChangeDto dto, CancellationToken cancellationToken = default);

        Task<Attachment> CreateAsync(Base64FileDto dto, CancellationToken cancellationToken = default);

        Task<IEnumerable<Attachment>> SaveDtoChangesToDatabaseAsync(IEnumerable<AttachmentChangeDto> dtos, bool withDelete = false);
    }
}