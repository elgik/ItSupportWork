using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Domain.Attachments
{
    // TODO: Хз воообще нужно ли это. Мб сделать интерфейс и переиспользовать
    // Типа есть коллекция аттачментов, которую можно менять (IHasMutableAttachments)
    public class AttachmentsMutationService(IAttachmentDomainService attachmentService) : IAttachmentsMutationService
    {
        public async Task UpdateAsync(IHasMutableAttachments request, IEnumerable<AttachmentChangeDto> attachmentDtos, CancellationToken cancellationToken = default)
        {
            foreach (var attachmentDto in attachmentDtos.Where(s => !s.FileId.HasValue))
            {
                var attachment = await attachmentService.CreateAsync(attachmentDto, cancellationToken);
                request.AddAttachmentId(attachment.Id);
            }

            foreach (var attachmentId in request.AttachmentIds.Where(s => !attachmentDtos.Any(x => x.FileId == s)))
            {
                request.RemoveAttachmentId(attachmentId);
            }
        }
    }
}
