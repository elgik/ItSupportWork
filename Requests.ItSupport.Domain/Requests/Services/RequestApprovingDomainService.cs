using Requests.ItSupport.Domain.Approvings;

namespace Requests.ItSupport.Domain.Requests.Services
{
    public class RequestApprovingDomainService(
        IApprovingRepository approvingRepository,
        IApprovingStageRepository approvingStageRepository,
        IApprovingDomainService approvingDomainService,
        // TODO: разбить этот сервис, иначе в итоге возникнут циклические зависимости
        IRequestDomainService requestDomainService) : IRequestApprovingDomainService
    {
        public async Task UpdateRequestApprovingFromJournalAsync(Request request, IEnumerable<SaveApprovingStageCommand> stages)
        {
            var approving = await approvingRepository.GetOrThrowAsync(request.Id);

            if (approving.StateId != ApprovingStateEnum.InProcess)
            {
                return;
            }

            foreach (var (stage, dto) in approving.Stages
                .Join(stages, stage => stage.Id, dto => dto.Id, (stage, dto) => (stage, dto)))
            {
                approving.ChangeStageAttachmentId(stage.Id, dto.AttachmentId);
            }

            await TryReturnRequestToWorkAfterApprovingUpdatingAsync(request, approving);
        }

        public async Task UpdateRequestApprovingFromRegisterAsync(Request request, IEnumerable<SaveApprovingStageCommand> stages)
        {
            var approving = await approvingRepository.GetOrThrowAsync(request.Id);

            if (approving.StateId != ApprovingStateEnum.InProcess)
            {
                return;
            }

            approving.RemoveStages(s => !stages.Any(x => x.Id == s.Id));

            foreach (var (stage, dto) in approving.Stages
                .Join(stages, stage => stage.Id, dto => dto.Id, (stage, dto) => (stage, dto)))
            {
                approving.ChangeStageAttachmentId(stage.Id, dto.AttachmentId);
                approving.ChangeStageApproverId(stage.Id, dto.Approver);
            }

            foreach (var dto in stages.Where(s => !s.Id.HasValue))
            {
                var stage = approving.MakeNewStage(dto.Approver, dto.Name, dto.NeedAttachment);
                await approvingStageRepository.CreateAsync(stage);
            }

            await TryReturnRequestToWorkAfterApprovingUpdatingAsync(request, approving);
        }

        public async Task ApproveCurrentStageOfRequestApprovingAsync(Request request, int whoApprovesId, string password)
        {
            if (!request.CurrentApprovingId.HasValue)
            {
                throw new InvalidOperationException("Попытка согласовать этап заявки без согласования");
            }

            var approving = await approvingRepository.GetOrThrowAsync(request.CurrentApprovingId.Value);

            await approvingDomainService.ApproveCurrentStageAsync(approving, whoApprovesId, password);

            await TryReturnRequestToWorkAfterApprovingUpdatingAsync(request, approving);
        }

        public async Task DisaproveCurrentStageOfRequestApprovingAsync(Request request, int whoDisaprovesId, string password, string rejectionCommentary)
        {
            if (!request.CurrentApprovingId.HasValue)
            {
                throw new InvalidOperationException("Попытка отклонить этап заявки без согласования");
            }

            var approving = await approvingRepository.GetOrThrowAsync(request.CurrentApprovingId.Value);
            await approvingDomainService.DisaproveCurrentStageAsync(approving, whoDisaprovesId, password);

            request.Reject(rejectionCommentary, whoDisaprovesId);
        }

        private async Task TryReturnRequestToWorkAfterApprovingUpdatingAsync(Request request, Approving requestApproving)
        {
            if (requestApproving.StateId == ApprovingStateEnum.Completed)
            {
                // TODO: Переход из "На согласовании" в "Отправлено". Должны подтягиваться автоматические группы-исполнители и т.д.
                await requestDomainService.StartWorkOnRequestAsync(request);
            }
        }
    }
}
