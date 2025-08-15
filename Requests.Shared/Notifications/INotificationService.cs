using Requests.Shared.Notifications.Dto;

namespace Requests.Shared.Notifications
{
    public interface INotificationService
    {
        public Task NotifyAsync(NotifyRequestDto dto);
    }
}
