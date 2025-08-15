using Coravel.Invocable;
using Requests.ServiceDesk.Database;
using Requests.ServiceDesk.Notifications;
using Requests.ServiceDesk.Requests.Repositories;
using Requests.ServiceDesk.Timers;

namespace Requests.WorkerService.Jobs
{
    public class EscalateRequestTimers(
        ServiceDeskDbContext dbContext,
        IServiceDeskRequestRepository requestRepository,
        ITimeCalculator timeCalculator,
        IServiceDeskNotificationService notificationService,
        ILogger<EscalateRequestTimers> logger) : IInvocable
    {
        public async Task Invoke()
        {
            logger.LogInformation("Запущена задача: Эскалация таймеров");

            var now = DateTime.Now;

            var requests = await requestRepository.GetRequestsWithRunningNotEscalatedTimers();

            if (requests.Count == 0)
            {
                return;
            }

            var requestsInfo = requests.Select(request =>
            {
                var (maxReaction, maxExecution) = RequestTimer.EscalationTime.Single(s => s.Key == request.PriorityId).Value;

                var schedule = request switch
                {
                    { Executor.Group: not null } => request.Executor.Group.WorkDays.Select(s => new WorkDayScheduleDto(s)),
                    { Executor.Employee.ExecutorGroup: not null } => request.Executor.Employee.ExecutorGroup.WorkDays.Select(s => new WorkDayScheduleDto(s)),
                    _ => [],
                };

                return new
                {
                    Request = request,
                    MustEscalateReaction = MustEscalate(request.ReactionTimer!, now, schedule, maxReaction),
                    MustEscalateExecution = MustEscalate(request.ExecutionTimer!, now, schedule, maxExecution),
                };
            });

            var expiredReactionRequests = requestsInfo
                .Where(s => s.MustEscalateReaction)
                .Select(s => s.Request)
                .ToList();

            var expiredExecutionRequests = requestsInfo
                .Where(s => s.MustEscalateExecution)
                .Select(s => s.Request)
                .ToList();

            if (expiredReactionRequests.Count == 0 && expiredExecutionRequests.Count == 0)
            {
                return;
            }

            foreach (var expiredReaction in expiredReactionRequests)
            {
                logger.LogInformation("Заявка с просрочкой по реакции, id: {id}, number: {number}", expiredReaction.Id, expiredReaction.Number);
            }

            foreach (var expiredExecution in expiredExecutionRequests)
            {
                logger.LogInformation("Заявка с просрочкой по исполнению, id: {id}, number: {number}", expiredExecution.Id, expiredExecution.Number);
            }

            expiredReactionRequests.ForEach(request => request.ReactionTimer!.EscalatedAt = now);
            expiredExecutionRequests.ForEach(request => request.ExecutionTimer!.EscalatedAt = now);

            // Мы всё ещё не можем выполнить это в рамках одной транзакции (отсутствует возможность создать disctributed transaction)
            // Единственное, что мы можем сделать - выбрать, будут ли письма отправлены до обновления полей заявок или после
            // Я выбрал "после", дабы исключить повторные отправки писем
            await dbContext.SaveChangesAsync();

            foreach (var request in expiredReactionRequests)
            {
                await notificationService.NotifyTimerExpiredAsync(request, true);
                logger.LogInformation("Уведомление о просрочке по реакции отправлено, id: {id}, number: {number}", request.Id, request.Number);
            }

            foreach (var request in expiredExecutionRequests)
            {
                await notificationService.NotifyTimerExpiredAsync(request, false);
                logger.LogInformation("Уведомление о просрочке по исполнению отправлено, id: {id}, number: {number}", request.Id, request.Number);
            }
        }

        private bool MustEscalate(RequestTimer timer, DateTime now, IEnumerable<WorkDayScheduleDto> workDays, TimeSpan max)
        {
            var schedule = workDays.Any()
                ? workDays
                : WorkDayScheduleDto.GetDefaultWorkWeek();

            return timer.StateId == RequestTimerStateEnum.Running
                && timer.EscalatedAt == null
                && (timer.Accumulated + timeCalculator.GetWorkingDuration(timer.LastEventDate, now, schedule)) > max;
        }
    }
}
