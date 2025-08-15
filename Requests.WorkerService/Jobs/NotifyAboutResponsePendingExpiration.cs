using Coravel.Invocable;
using Requests.ServiceDesk.Notifications;
using Requests.ServiceDesk.Requests.Repositories;

namespace Requests.WorkerService.Jobs
{
    public class NotifyAboutResponsePendingExpiration(
        IServiceDeskRequestRepository requestRepository,
        IServiceDeskNotificationService notificationService,
        ILogger<NotifyAboutResponsePendingExpiration> logger) : IInvocable
    {
        public async Task Invoke()
        {
            logger.LogInformation("Запущена задача: Оповещение заявителей об ожидающих ответа заявках");

            var requests = await requestRepository.GetResponsePendingRequestsForNotification();
            if (requests.Count == 0)
            {
                return;
            }

            logger.LogInformation("Найдено {count} заявок с приближающейся просрочкой", requests.Count);

            foreach (var request in requests)
            {
                await notificationService.NotifyRequesterAboutResponsePendingExpiration(request);
                logger.LogInformation("Уведомление о просрочке ответа по заявке отправлено, id: {id}, number: {number}", request.Id, request.Number);
            }
        }
    }
}
