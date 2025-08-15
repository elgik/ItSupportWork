using Requests.Shared.FileStorage;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Domain.Attachments
{
    public interface IAttachmentDomainService
    {
        Task<Attachment> CreateAsync(string? fileName, string? contentBase64, Stream? fileStream = null, CancellationToken cancellationToken = default);
        Task<Attachment> CreateAsync(AttachmentChangeDto dto, CancellationToken cancellationToken = default);
        Task<Attachment> CreateAsync(Base64FileDto dto, CancellationToken cancellationToken = default);
    }
}