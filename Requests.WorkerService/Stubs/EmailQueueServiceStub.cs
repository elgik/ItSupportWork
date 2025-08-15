using Krost.EmailSending.Core;

namespace Requests.WorkerService.Stubs
{
    public class EmailQueueServiceStub(
        IEmailQueueService emailQueueService,
        IConfiguration configuration) : IEmailQueueService
    {
        public async Task EnqueueEmailAsync(EmailDto dto)   
        {
            if (!configuration.GetValue("UseStubs", false))
            {
                await emailQueueService.EnqueueEmailAsync(dto);
                return;
            }

            dto.Body += string.Join(";", dto.ReceiversEmails);

            dto.ReceiversEmails = 
            [
                "popovdp@krost.ru",
                "plaksinaud@krost.ru",
            ];

            await emailQueueService.EnqueueEmailAsync(dto);
        }
    }
}
