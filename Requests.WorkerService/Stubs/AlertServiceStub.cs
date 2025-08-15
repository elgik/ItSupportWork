using Krost.UI.Notifications;

namespace Requests.WorkerService.Stubs
{
    public class AlertServiceStub(
        IAlertService alertService,
        IConfiguration configuration) : IAlertService
    {
        public Task CreateAsync(CreateAlertRequestDto dto)
        {
            if (!configuration.GetValue("UseStubs", false))
            {
                return alertService.CreateAsync(dto);
            }

            var request = dto with
            {
                BodyText = dto.BodyText + "<br>" + string.Join("; ", dto.ReceiversIds),
                ReceiversIds = 
                [
                    18822,
                    13625,
                ],
            };

            return alertService.CreateAsync(request);
        }
    }
}
