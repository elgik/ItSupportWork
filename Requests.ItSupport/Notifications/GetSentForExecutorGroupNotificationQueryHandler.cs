using Microsoft.EntityFrameworkCore;
using Requests.ItSupport.Domain;
using Requests.ItSupport.Infrastructure;
using Requests.Shared.Notifications;
using Requests.Shared.Notifications.Dto;

namespace Requests.ItSupport.Application.Notifications
{
    public class GetSentForExecutorGroupNotificationQueryHandler(ItSupportDbContext dbContext)
    {
        public const int REQUEST_SENT_NOTIFY_EXECUTOR = 127;

        public async Task<NotifyRequestDto?> BuildAsync(int requestId, int groupId)
        {
            var data = await dbContext.Requests
                .Where(s => s.Id == requestId && s.Executor!.TypeId == EmployeeOrGroupTypeEnum.Group && s.Executor.GroupId == groupId)
                .Select(s => new
                {
                    s.Id,
                    s.Number,
                    s.RequestDate,
                    s.Service,
                    s.Subject,
                    s.Requester,
                    Receivers = s.Executor!.Group!.Employees.Select(s => new { s.Id, s.Email }),
                })
                .FirstOrDefaultAsync();

            if (data == null)
            {
                return null;
            }

            var subject = "Поддержка ИС: Новая заявка";

            var requestAnchor = SharedNotificationTemplates.GetNumberDateAnchor(data.Id, data.Number, data.RequestDate, LinkSectionEnum.ItSupport, LinkPageTypeEnum.Register);

            var body = $@"
            <p>Отправлена новая заявка на поддержку/развитие ИС {requestAnchor}</p>
            <p></p>

            <p><b>Сервис:</b> {data.Service?.Name}</p>
            <p><b>Тема:</b> {data.Subject}</p>
            <p><b>Заявитель:</b> {SharedNotificationTemplates.GetEmployeeFullInfoString(data.Requester)}</p>
            ";

            var alert = new NotifyRequestAlertDto($"{SharedNotificationTemplates.GetServiceSubjectString(data.Service?.Name, data.Subject)} от {data.Requester?.Initials}")
            {
                HeaderText = "Тех. поддержка: Новая заявка",
                Buttons = [SharedNotificationTemplates.GetOpenCardButton(data.Id, LinkSectionEnum.ItSupport, LinkPageTypeEnum.Register)],
            };

            return new NotifyRequestDto(
                data.Receivers.Select(s => (s.Id, s.Email)),
                REQUEST_SENT_NOTIFY_EXECUTOR,
                new(subject, body),
                alert);
        }
    }
}
