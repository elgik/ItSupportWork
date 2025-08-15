using Requests.Shared.FileStorage.Dto;

namespace Requests.Shared.FileStorage
{
    public class AttachmentService<TAttachmentRepository>(
        IFileStorageRepository fileStorageRepository, 
        TAttachmentRepository attachmentRepository)
        : IAttachmentService<TAttachmentRepository>
        where TAttachmentRepository : IAttachmentRepository
    {
        public async Task<Attachment> CreateAsync(AttachmentChangeDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.FileName);

            var attachment = await MakeAttachmentAsync(dto, cancellationToken);

            await attachmentRepository.CreateAsync(attachment);

            return attachment;
        }

        public async Task<Attachment> CreateAsync(Base64FileDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Content);

            var path = await fileStorageRepository.SaveFileAsync(dto.Name, dto.Content, cancellationToken);
            var attachment = new Attachment(path, dto.Name);

            await attachmentRepository.CreateAsync(attachment);

            return attachment;
        }

        public async Task<IEnumerable<Attachment>> SaveDtoChangesToDatabaseAsync(IEnumerable<AttachmentChangeDto> dtos, bool withDelete = false)
        {
            if (!dtos.Any())
            {
                return [];
            }

            var ids = dtos
                .Where(s => s.FileId.HasValue)
                .Select(s => s.FileId!.Value);
            var attachments = (await attachmentRepository.GetManyAsync(ids)).ToList();

            var deleteIds = dtos
                .Where(s => s.FileId.HasValue && s.IsDeleted)
                .Select(s => s.FileId!.Value);

            if (withDelete)
            {
                attachmentRepository.DeleteMany(attachments.Where(s => deleteIds.Contains(s.Id)));
            }

            attachments.RemoveAll(s => deleteIds.Contains(s.Id));

            foreach (var (entity, dto) in attachments.Join(dtos, entity => entity.Id, command => command.FileId, (entity, command) => (entity, command)))
            {
                entity.Commentary = dto.Commentary;
                entity.TypeId = dto.TypeId;
            }

            var newAttachments = new List<Attachment>();
            foreach (var dto in dtos.Where(s => !s.FileId.HasValue))
            {
                var created = await MakeAttachmentAsync(dto);
                newAttachments.Add(created);
            }

            await attachmentRepository.CreateManyAsync(newAttachments);

            return [.. attachments, .. newAttachments];
        }

        private async Task<Attachment> MakeAttachmentAsync(AttachmentChangeDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.FileName);

            var path = dto switch
            {
                { FileStream: not null } => await fileStorageRepository.SaveFileAsync(dto.FileName, dto.FileStream, cancellationToken),
                { ContentBase64: not null } => await fileStorageRepository.SaveFileAsync(dto.FileName, dto.ContentBase64, cancellationToken),
                _ => throw new InvalidOperationException(),
            };

            return new(path, dto.FileName, dto.Commentary, dto.TypeId);
        }
    }
}
