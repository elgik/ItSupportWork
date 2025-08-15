using Coravel.Invocable;
using Requests.ServiceDesk.Database;
using Requests.ServiceDesk.History;
using Requests.ServiceDesk.Notifications;
using Requests.ServiceDesk.Requests.Entities;
using Requests.ServiceDesk.Requests.Repositories;
using Requests.ServiceDesk.Requests.Services;

namespace Requests.WorkerService.Jobs
{
    public class RejectRequestsInResponsePending(
        ServiceDeskDbContext dbContext,
        IServiceDeskRequestRepository requestRepository,
        IServiceDeskRequestDomainService requestDomainService,
        IServiceDeskNotificationService notificationService,
        IServiceDeskHistoryService historyService,
        ILogger<RejectRequestsInResponsePending> logger) : IInvocable
    {
        public async Task Invoke()
        {
            logger.LogInformation("Запущена задача: Отклонение ожидающих ответа заявок");

            var requests = await requestRepository.GetResponsePendingRequestsForRejection();
            if (requests.Count == 0)
            {
                return;
            }

            logger.LogInformation("Найдено {count} заявок с просроченным ответом для отклонения", requests.Count);

            var reason = $"По заявке не получен ответ в течение {ServiceDeskRequestBase.RESPONSE_PENDING_MAX_IN_DAYS} дней. При необходимости создайте новую заявку";

            foreach (var request in requests)
            {
                requestDomainService.Reject(request, new()
                {
                    Id = default,
                    Reason = reason,
                });

                historyService.CreateVersion(request, ServiceDeskHistoryOperationNames.REJECT);

                logger.LogInformation("Заявка с просроченным ответом отклонена, id: {id}, number: {number}", request.Id, request.Number);
            }

            await dbContext.SaveChangesAsync();
            logger.LogInformation("Заявки отклонены");

            foreach (var request in requests)
            {
                await notificationService.NotifyRequesterThatRequestRejectedBecauseResponsePendingExpired(request);
                logger.LogInformation("Уведомление об отклонении заявки с просроченным ответом отправлено, id: {id}, number: {number}", request.Id, request.Number);
            }
        }
    }
}
