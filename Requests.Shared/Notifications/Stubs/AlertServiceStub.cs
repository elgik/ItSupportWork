using Krost.UI.Notifications;
using Microsoft.Extensions.Configuration;

namespace Requests.Shared.Notifications.Stubs
{
    public class AlertServiceStub(
        IAlertService alertService,
        IConfiguration configuration,
        ICurrentUserRepository currentUserProvider) : IAlertService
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
                ReceiversIds = [currentUserProvider.GetId()],
            };

            return alertService.CreateAsync(request);
        }
    }
}
