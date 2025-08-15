using Requests.ItSupport.Application.Approvings;
using Requests.ItSupport.Application.History;
using Requests.ItSupport.Application.Kanban;
using Requests.ItSupport.Application.Web.Write.Dtos;
using Requests.ItSupport.Domain.Attachments;
using Requests.ItSupport.Domain.ChatMessages;
using Requests.ItSupport.Domain.Kanban;
using Requests.ItSupport.Domain.Requests;
using Requests.ItSupport.Domain.Requests.Interfaces;
using Requests.ItSupport.Domain.Requests.Services;
using Requests.ItSupport.Domain.WorkTasks;
using Requests.ItSupport.Infrastructure;
using Requests.Shared;

namespace Requests.ItSupport.Application
{
    public class RequestApplicationCommandService(
        ICurrentUserRepository currentUserRepository,
        IRequestNumberProvider requestNumberProvider,
        IRequestRepository requestRepository,
        IRequestServiceRepository serviceRepository,
        IRequestModuleRepository moduleRepository,
        IAttachmentDomainService attachmentService,
        IRequestDomainService requestService,
        IRequestApprovingDomainService requestApprovingService,
        IChatMessageRepository chatMessageRepository,
        IRequestHistoryApplicationService historyApplicationService,
        IAttachmentsMutationService updateRequestAttachmentsService,
        IWorkTaskRepository workTaskRepository,
        ItSupportDbContext dbContext) : IRequestApplicationCommandService
    {
        private int CurrentUserId => currentUserRepository.GetId();

        public async Task SaveFromJournalAsync(SaveFromJournalRequestDto dto)
        {
            var isUpdate = dto.Id.HasValue;

            var request = isUpdate
                ? await requestRepository.GetOrThrowAsync(dto.Id!.Value)
                : await Request.CreateAsync(requestNumberProvider);

            if (!isUpdate)
            {
                await requestRepository.CreateAsync(request);
            }

            var service = dto.ServiceId.HasValue
                ? await serviceRepository.GetOrThrowAsync(dto.ServiceId.Value)
                : null;

            var module = dto.ModuleId.HasValue
                ? await moduleRepository.GetOrThrowAsync(dto.ModuleId.Value)
                : null;

            request.SetServiceModule(service, module);

            request.SetGeneralDataFromJournal(
                dto.RequesterId,
                dto.ObjectId,
                dto.RequestTypeId,
                dto.ImportanceId,
                dto.Subject,
                dto.Description,
                dto.IsWithoutSpecification,
                dto.RequesterSupervisorId,
                dto.CopyAccessFromEmployeeId);

            await updateRequestAttachmentsService.UpdateAsync(request, dto.Attachments);

            await requestApprovingService.UpdateRequestApprovingFromJournalAsync(request, dto.Stages);

            var operation = isUpdate
                ? RequestHistoryOperations.UPDATE_FROM_JOURNAL
                : RequestHistoryOperations.CREATE;
            await historyApplicationService.CreateVersionIfDifferenentAsync(request, operation);

            await dbContext.SaveChangesAsync();
        }

        public async Task SaveFromRegisterAsync(SaveFromRegisterRequestDto dto)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.Id);

            var service = dto.ServiceId.HasValue
                ? await serviceRepository.GetOrThrowAsync(dto.ServiceId.Value)
                : null;

            var module = dto.ModuleId.HasValue
                ? await moduleRepository.GetOrThrowAsync(dto.ModuleId.Value)
                : null;

            request.SetServiceModule(service, module);

            request.SetGeneralDataFromRegister(
                dto.RequesterId,
                dto.ObjectId,
                dto.RequestTypeId,
                dto.ImportanceId,
                dto.Subject,
                dto.Description,
                dto.IsWithoutSpecification,
                dto.CopyAccessFromEmployeeId);

            if (dto.WithExecutorChange && dto.Executor != null)
            {
                request.ManuallyAssignTo(dto.Executor);
            }

            await updateRequestAttachmentsService.UpdateAsync(request, dto.Attachments);

            await requestApprovingService.UpdateRequestApprovingFromRegisterAsync(request, dto.Stages);

            await historyApplicationService.CreateVersionIfDifferenentAsync(request, RequestHistoryOperations.UPDATE_FROM_REGISTER);
        }

        public async Task SaveFromKanbanAsync(UpdateRequestFromKanbanDto dto, CancellationToken cancellationToken = default)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.Id, cancellationToken);

            // TODO: проверка на этап

            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Subject);

            request.SetGeneralDataFromKanban(
                dto.Subject,
                dto.Solution,
                dto.AnalystId,
                dto.ComplexityId,
                dto.ImportanceId,
                dto.Tags);

            await updateRequestAttachmentsService.UpdateAsync(request, dto.Attachments, cancellationToken);

            await historyApplicationService.CreateVersionIfDifferenentAsync(request, RequestHistoryOperations.UPDATE_FROM_KANBAN);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task SendFromJournalAsync(SendRequestDto dto)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.Id);

            await requestService.SendFromDraftAsync(request, CurrentUserId);

            if (dto.RequesterSupervisorPassword != null)
            {
                await requestApprovingService.ApproveCurrentStageOfRequestApprovingAsync(request, CurrentUserId, dto.RequesterSupervisorPassword);
            }

            //dbContext.OutboxMessages.Add(new(new RequestSentIntegrationEvent(request.Id)));

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.SEND);

            await dbContext.SaveChangesAsync();
        }

        public async Task CloseAsync(CloseRequestDto dto)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.Id);

            await requestService.CloseFromJournalAsync(
                request,
                new(dto.GradeId, dto.GradeCommentary),
                CurrentUserId);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.CLOSE);

            await dbContext.SaveChangesAsync();
        }

        public async Task ApproveAsync(ChangeApprovingStageStateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto.Password);

            var request = await requestRepository.GetOrThrowAsync(dto.RequestId);

            await requestApprovingService.ApproveCurrentStageOfRequestApprovingAsync(request, CurrentUserId, dto.Password);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.APPROVE);

            await dbContext.SaveChangesAsync();
        }

        public async Task DisapproveAsync(ChangeApprovingStageStateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto.Password);
            ArgumentNullException.ThrowIfNull(dto.RejectionCommentary);

            var request = await requestRepository.GetOrThrowAsync(dto.RequestId);

            await requestApprovingService.DisaproveCurrentStageOfRequestApprovingAsync(request, CurrentUserId, dto.Password, dto.RejectionCommentary);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.REJECT);

            await dbContext.SaveChangesAsync();
        }

        public async Task RejectAsync(RejectRequestDto dto)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.RequestId);

            request.Reject(dto.RejectionCommentary, CurrentUserId);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.REJECT);

            await dbContext.SaveChangesAsync();
        }

        public async Task CompleteAsync(CompleteRequestDto dto)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.Id);

            await requestService.CompleteFromRegisterAsync(request, CurrentUserId, dto.Solution);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.COMPLETE);

            await dbContext.SaveChangesAsync();
        }

        public async Task MoveToArchiveAsync(int id)
        {
            var request = await requestRepository.GetOrThrowAsync(id);

            request.MoveToArchived();

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.DELETE);

            await dbContext.SaveChangesAsync();
        }

        public async Task EditAsync(int id)
        {
            var request = await requestRepository.GetOrThrowAsync(id);

            request.Edit(CurrentUserId);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.EDIT);

            await dbContext.SaveChangesAsync();
        }

        public async Task ReturnAsync(ReturnRequestDto dto)
        {
            var request = await requestRepository.GetOrThrowAsync(dto.RequestId);

            await requestService.StartWorkOnRequestAsync(request);

            var attachment = dto.Info.Attachment != null
                ? await attachmentService.CreateAsync(dto.Info.Attachment)
                : null;

            var chatMessage = new ChatMessage(
                request.Id,
                ChatTypeEnum.RequesterChat,
                CurrentUserId,
                dto.Info.Commentary,
                attachment?.Id);
            await chatMessageRepository.CreateAsync(chatMessage);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.RETURN_TO_WORK);

            await dbContext.SaveChangesAsync();
        }

        public async Task TakeToWorkAsync(int id)
        {
            var request = await requestRepository.GetOrThrowAsync(id);

            request.TakeToWork(CurrentUserId);

            await historyApplicationService.CreateVersionAsync(request, RequestHistoryOperations.TAKE_TO_WORK);

            await dbContext.SaveChangesAsync();
        }

        public async Task MoveToStageAsync(int id, KanbanStageEnum stage, CancellationToken cancellationToken = default)
        {
            var request = await requestRepository.GetOrThrowAsync(id, cancellationToken);

            // TODO: если юзер - аналитик, этап - идея и аналитик или сложность не заполнены - заполнить

            //if (ticket.Info.CurrentStageId == KanbanStageEnum.Idea)
            //{
            //    var userClaims = await serviceDeskUserReporitory.GetUserAsync(staticWrapper.GetCurrentUserId());
            //    if (!ticket.AnalystId.HasValue && userClaims.IsAnalyst)
            //    {
            //        ticket.AnalystId = staticWrapper.GetCurrentUserId();
            //    }
            //    if (!ticket.ComplexityId.HasValue)
            //    {
            //        ticket.ComplexityId = (int)ComplexityEnum.Scooter;
            //    }
            //}

            request.MoveToStage(stage);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> TransformToTaskAsync(int id, CancellationToken cancellationToken = default)
        {
            var request = await requestRepository.GetOrThrowAsync(id, cancellationToken);
            var task = request.MakeNewTask();

            await workTaskRepository.CreateAsync(task, cancellationToken);

            request.MoveToStage(KanbanStageEnum.TaskList);

            await dbContext.SaveChangesAsync(cancellationToken);

            return task.Id;
        }
    }
}
