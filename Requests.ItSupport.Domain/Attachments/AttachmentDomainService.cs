using Requests.Shared.FileStorage;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Domain.Attachments
{
    public class AttachmentDomainService(
        IFileStorageRepository fileStorageRepository, 
        IAttachmentRepository attachmentRepository) : IAttachmentDomainService
    {
        public async Task<Attachment> CreateAsync(AttachmentChangeDto dto, CancellationToken cancellationToken = default)
            => await CreateAsync(dto.FileName, dto.ContentBase64, dto.FileStream, cancellationToken);

        public async Task<Attachment> CreateAsync(Base64FileDto dto, CancellationToken cancellationToken = default)
            => await CreateAsync(dto.Name, dto.Content, cancellationToken: cancellationToken);

        public async Task<Attachment> CreateAsync(string? fileName, string? contentBase64, Stream? fileStream = null, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);


            var filePath = (contentBase64, fileStream) switch
            {
                (not null, _) => await fileStorageRepository.SaveFileAsync(fileName, contentBase64, cancellationToken),
                (_, not null) => await fileStorageRepository.SaveFileAsync(fileName, fileStream, cancellationToken),
                _ => null,
            } ?? throw new InvalidOperationException("Некорректные данные");

            var attachment = new Attachment(filePath, fileName);

            await attachmentRepository.CreateAsync(attachment);

            return attachment;
        }
    }
}
