using Krost.EmailSending.Core;
using Microsoft.Extensions.Configuration;

namespace Requests.Shared.Notifications.Stubs
{
    public class EmailQueueServiceStub(
        IEmailQueueService emailQueueService,
        IConfiguration configuration,
        ICurrentUserRepository currentUserProvider) : IEmailQueueService
    {
        public async Task EnqueueEmailAsync(EmailDto dto)
        {
            if (!configuration.GetValue("UseStubs", false))
            {
                await emailQueueService.EnqueueEmailAsync(dto);
                return;
            }

            var currentUserEmail = currentUserProvider.GetEmail();
            if (currentUserEmail == null)
            {
                return;
            }

            dto.Body += string.Join(";", dto.ReceiversEmails);
            dto.ReceiversEmails = [currentUserEmail];

            await emailQueueService.EnqueueEmailAsync(dto);
        }
    }
}
