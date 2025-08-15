using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Domain.Attachments
{
    public interface IAttachmentsMutationService
    {
        Task UpdateAsync(IHasMutableAttachments request, IEnumerable<AttachmentChangeDto> attachmentDtos, CancellationToken cancellationToken = default);
    }
}