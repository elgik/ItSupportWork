using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.Employees;
using Requests.ItSupport.Domain.Kanban;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.ItSupport.Domain.Requests.Interfaces;
using Requests.ItSupport.Domain.WorkTasks;
using Requests.Shared;
using Requests.Shared.AccessOptions;
using Requests.Shared.Common;
namespace Requests.ItSupport.Domain.Requests.Services
{
    public class RequestDomainService(
        IAccessOptionsRepository accessOptionsRepository,
        IRequestRepository requestRepository,
        IRequestApprovalStageCalculator approvalStageCalculator,
        IWorkTaskRepository workTaskRepository,
        IApprovingRepository approvingRepository,
        IEmployeeVacationInfoProvider vacationInfoProvider) : IRequestDomainService
    {
        public async Task SendFromDraftAsync(Request request, int whoSendingId, CancellationToken cancellationToken = default)
        {
            if (!request.IsDataValidForSending())
            {
                throw new InvalidOperationException("Некорректные данные для отправки");
            }

            ArgumentNullException.ThrowIfNull(request.Service);
            var canSend = await accessOptionsRepository.HasOptionAsync(whoSendingId, "HelpDesk", KrostProgramsIds.HELP_DESK)
                || await accessOptionsRepository.HasOptionAsync(whoSendingId, "ServiceDesk_ОтправлятьБезОграничений", KrostProgramsIds.HELP_DESK)
                || !await requestRepository.HasUnclosedAsync(whoSendingId, request.Service.Id, cancellationToken);

            if (!canSend)
            {
                throw new InvalidOperationException("Нельзя отправлять новые заявки пока Вы не закрыли или не вернули уже выполненные заявки");
            }

            var stages = await approvalStageCalculator.CalculateAsync(request);

            if (stages.Any())
            {
                var approving = Approving.Create(stages);
                await approvingRepository.CreateAsync(approving);

                request.AddApproving(approving);
            }
            else
            {
                await StartWorkOnRequestAsync(request, cancellationToken);
            }
        }

        public async Task CompleteFromRegisterAsync(Request request, int whoCompletesId, string solution, CancellationToken cancellationToken = default)
        {
            // Проверка и т.д.

            if (request.IsKanbanRequest)
            {
                var tasks = await workTaskRepository.GetByRequestIdAsync(request.Id, cancellationToken);
                if (!tasks.Any() || tasks.Any(s => s.StageId != KanbanStageEnum.Completed))
                {
                    throw new InvalidOperationException("Проводка заявки отменена, т.к. найдены незавершённые задачи или нет ни одной задачи в канбане");
                }
            }

            request.Complete(solution, whoCompletesId);
        }

        public async Task CloseFromJournalAsync(Request request, RequestGrade grade, int whoClosingId, CancellationToken cancellationToken = default)
        {
            if (request.IsKanbanRequest)
            {
                var tasks = await workTaskRepository.GetByRequestIdAsync(request.Id, cancellationToken);
                foreach (var task in tasks)
                {
                    task.MoveToCompletedOnClosingFromJournal(whoClosingId);
                }
            }

            request.Close(grade);
        }

        public async Task StartWorkOnRequestAsync(Request request, CancellationToken cancellationToken = default)
        {
            // При возврате заявки в работу мы должны:
            // 1. Если текущий исполнитель - сотрудник и он не в отпуске - заново назначить её на него
            // 2. Если группа или в отпуске - назначить автоматически рассчитываемую группу

            var shouldAssignGroup = request.Executor switch
            {
                { TypeId: EmployeeOrGroupTypeEnum.Employee, EmployeeId: not null }
                    => await vacationInfoProvider.IsInVacationAsync(request.Executor.EmployeeId.Value),
                _ => false,
            };

            if (shouldAssignGroup)
            {
                var defaultGroupId = GetDefaultExecutionGroupId(request);
                request.AutomaticallyAssignTo(EmployeeOrGroup.FromGroupId(defaultGroupId), true);
            }
            else
            {
                ArgumentNullException.ThrowIfNull(request.Executor);
                request.AutomaticallyAssignTo(request.Executor, true);
            }
        }

        private static int GetDefaultExecutionGroupId(Request request)
        {
            return request switch
            {
                { Service.Id: RequestServiceKnownIds.BUH_ZUP_ONE_S } => ExecutionGroup.ONE_S_USO_SUPPORT_GROUP_ID,
                _ => ExecutionGroup.IT_SUPPORT_EXECUTORS_GROUP_ID,
            };
        }
    }
}
