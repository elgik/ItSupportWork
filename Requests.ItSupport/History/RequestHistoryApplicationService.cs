using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.History;
using Requests.ItSupport.Domain.Requests;
using Requests.Shared.FileStorage;
using Requests.Shared.History;
using System.Text.Json;

namespace Requests.ItSupport.Application.History
{
    public class RequestHistoryApplicationService(
        IApprovingRepository approvingRepository,
        IAttachmentRepository attachmentRepository,
        IEntityHistoryVersionRepository historyVersionRepository) : IRequestHistoryApplicationService
    {
        public async Task CreateVersionAsync(Request request, string operationName)
            => await CreatePrivateAsync(request, operationName, false);

        public async Task CreateVersionIfDifferenentAsync(Request request, string operationName)
            => await CreatePrivateAsync(request, operationName, true);

        private async Task CreatePrivateAsync(Request request, string operationName, bool withComparison)
        {
            var approving = request.CurrentApprovingId.HasValue
                ? await approvingRepository.GetOrThrowAsync(request.CurrentApprovingId.Value)
                : null;

            var attachments = await attachmentRepository.GetManyAsync(request.AttachmentIds);

            var json = JsonSerializer.Serialize(new RequestHistorySnapshotDto(request, approving, attachments));

            if (withComparison)
            {
                var lastVersion = await historyVersionRepository.GetLastByEntityIdAsync(request.Id);
                if (lastVersion?.EntitySerialized == json)
                {
                    return;
                }
            }

            var version = new EntityHistoryVersion(request, json, operationName);
            await historyVersionRepository.CreateAsync(version);
        }
    }
}
