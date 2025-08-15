namespace Requests.Shared.Notifications.Dto
{
    public record class NotifyRequestDto(
        IEnumerable<(int EmployeeId, string? Email)> Receivers,
        int? NotificationTypeId,
        NotifyRequestEmailDto? Email,
        NotifyRequestAlertDto? Alert,
        string? EntityType = null,
        int? EntityId = null,
        bool SendToCurrentUser = false);
}
