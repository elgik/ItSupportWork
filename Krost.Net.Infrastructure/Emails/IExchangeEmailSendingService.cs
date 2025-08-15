
namespace Krost.Net.Infrastructure.Emails
{
    public interface IExchangeEmailSendingService
    {
        Task SendAsync(string subject, string body, IEnumerable<string> recipients);
        Task SendAsync(string subject, string body, IEnumerable<string> recipientEmails, IEnumerable<(string FileName, byte[] Content)> attachments);
    }
}