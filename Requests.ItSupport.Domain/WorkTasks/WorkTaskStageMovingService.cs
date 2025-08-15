using Requests.ItSupport.Domain.Kanban;
using Requests.ItSupport.Domain.Requests;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.ItSupport.Domain.Requests.Interfaces;
using Requests.ItSupport.Domain.Requests.Services;
using Requests.Shared;

namespace Requests.ItSupport.Domain.WorkTasks
{
    public class WorkTaskStageMovingService(
        IRequestRepository requestRepository,
        IWorkTaskRepository workTaskRepository,
        ICurrentUserRepository currentUserRepository,
        IRequestDomainService requestDomainService) : IWorkTaskStageMovingService
    {
        private int CurrentUserId => currentUserRepository.GetId();

        public async Task MoveToStageAsync(WorkTask task, MoveWorkTaskToStageCommand command, CancellationToken cancellationToken = default)
        {
            var request = await requestRepository.GetOrThrowAsync(task.RequestId, cancellationToken);

            if (task.StageId == KanbanStageEnum.Completed
                || request.StateId == RequestStateEnum.Rejected
                || request.IsArchived)
            {
                throw new InvalidOperationException("Нельзя редактировать, т.к. задача выполнена или родительская заявка отклонена/в архиве");
            }

            if (command.StageId == KanbanStageEnum.AnalystTesting)
            {
                await MoveToAnalystTestingAsync(task, request, command, cancellationToken);
            }
            if (command.StageId == KanbanStageEnum.RequesterTesting)
            {
                await MoveToRequesterTestingAsync(task, request, command, cancellationToken);
            }
            else if (command.StageId == KanbanStageEnum.Completed)
            {
                await MoveToCompletedAsync(task, request, command, cancellationToken);
            }
            else
            {
                task.MoveToStage(command.StageId);
            }
        }

        private async Task MoveToAnalystTestingAsync(WorkTask task, Request request, MoveWorkTaskToStageCommand command, CancellationToken cancellationToken = default)
        {
            task.MoveToStage(command.StageId);
            // TODO: Возврат обычного пользователя. Тут должна быть проверка на дату смены состояния и наличие сообщений
            // Но я не уверен, что обычные пользователи вообще сейчас могут пользоваться канбаном. Нужно уточнить

            // Если родительская заявка в состоянии "Выполнена", то при возврате с тестирования заявителем нам нужно вернуть её в работу
            if (task.StageId == KanbanStageEnum.RequesterTesting && request.StateId is RequestStateEnum.Completed)
            {
                await requestDomainService.StartWorkOnRequestAsync(request, cancellationToken);
            }
        }

        private async Task MoveToRequesterTestingAsync(WorkTask task, Request request, MoveWorkTaskToStageCommand command, CancellationToken cancellationToken = default)
        {
            var otherTasks = await workTaskRepository.GetByRequestIdAsync(request.Id, cancellationToken);
            var shouldCompleteRequest = !otherTasks.Any()
                || otherTasks.All(s => s.StageId is KanbanStageEnum.RequesterTesting or KanbanStageEnum.Completed);

            task.MoveToStage(command.StageId);

            if (shouldCompleteRequest)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(request.ExecutionCommentary);
                request.Complete(request.ExecutionCommentary, CurrentUserId);
            }
        }

        private async Task MoveToCompletedAsync(WorkTask task, Request request, MoveWorkTaskToStageCommand command, CancellationToken cancellationToken = default)
        {
            var otherTasks = await workTaskRepository.GetByRequestIdAsync(request.Id, cancellationToken);
            var shouldCloseRequest = !otherTasks.Any()
                || otherTasks.All(s => s.StageId == KanbanStageEnum.Completed);

            task.MoveToStage(command.StageId);

            if (shouldCloseRequest)
            {
                ArgumentNullException.ThrowIfNull(command.Grade);
                request.Close(command.Grade);
            }
        }
    }
}
