using Coravel.Invocable;
using Requests.ServiceDesk.Database;
using Requests.ServiceDesk.History;
using Requests.ServiceDesk.Requests.Repositories;
using Requests.ServiceDesk.Requests.Services;
using Requests.ServiceDesk.Timers;
using Requests.Shared.Common;

namespace Requests.WorkerService.Jobs
{
    public class CloseServiceDeskRequests(
        ServiceDeskDbContext dbContext,
        IServiceDeskRequestRepository requestRepository, 
        IServiceDeskRequestDomainService domainService,
        IServiceDeskHistoryService historyService,
        ILogger<CloseServiceDeskRequests> logger) : IInvocable
    {
        public async Task Invoke()
        {
            logger.LogInformation("Запущена задача: Автоматическое закрытие заявок");

            var requests = await requestRepository.GetManyForAutomaticClosingAsync();

            logger.LogInformation("Найдено заявок для закрытия {count}", requests.Count);

            if (requests.Count == 0)
            {
                return;
            }

            foreach (var request in requests)
            {
                request.Close(new(GradeEnum.Five, "Заявка закрыта автоматически. Если вас не устроил результат работы, создайте новую заявку."));

                if (!request.OldId.HasValue)
                {
                    domainService.AddTimerEvent(request, TimerEventOperationTypeEnum.Close);

                    historyService.CreateVersion(request, ServiceDeskHistoryOperationNames.CLOSE);
                }

                logger.LogInformation("Закрыта заявка, id: {id}, number: {number}", request.Id, request.Number);
            }

            await dbContext.SaveChangesAsync();

            logger.LogInformation("Закрытие заявок, SaveChanges отработал");
        }
    }
}
