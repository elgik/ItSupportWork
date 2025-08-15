using Coravel.Invocable;
using Requests.ServiceDesk.Database;
using Requests.ServiceDesk.Notifications;
using Requests.ServiceDesk.Requests.Repositories;
using Requests.ServiceDesk.Requests.Services;

namespace Requests.WorkerService.Jobs
{
    public class ResumePausedRequests(
        ServiceDeskDbContext dbContext,
        IServiceDeskRequestRepository requestRepository,
        IServiceDeskRequestDomainService requestDomainService,
        IServiceDeskNotificationService notificationService,
        ILogger<ResumePausedRequests> logger) : IInvocable
    {
        public async Task Invoke()
        {
            logger.LogInformation("Запущена задача: Возобновление приостановленных заявок");

            var pausedRequests = await requestRepository.GetPausedRequestsForResuming();
            if (pausedRequests.Count == 0)
            {
                return;
            }

            logger.LogInformation("Найдено {count} заявок для возобновления работы", pausedRequests.Count);

            foreach (var request in pausedRequests)
            {
                logger.LogInformation("По заявке возобновлена работа, id: {id}, number: {number}", request.Id, request.Number);
                requestDomainService.ResumeExecution(request);
            }

            await dbContext.SaveChangesAsync();

            foreach (var request in pausedRequests)
            {
                await notificationService.NotifyNewExecutorAboutAssignmentAsync(request);
                logger.LogInformation("Уведомление после возобновления работы отправлено, id: {id}, number: {number}", request.Id, request.Number);
            }
        }
    }
}
