using Microsoft.Exchange.WebServices.Data;
using System.Net;
using System.Text.RegularExpressions;
using Task = System.Threading.Tasks.Task;

namespace Krost.Net.Infrastructure.Emails
{
    public partial class ExchangeEmailSendingService : IExchangeEmailSendingService
    {
        private const string _userName = "oasu_notification";
        private const string _password = "u3ai9E3h";
        private const string _emailAddress = "oasu_notification@krost.net";

        public async Task SendAsync(string subject, string body, IEnumerable<string> recipients)
            => await SendAsync(subject, body, recipients, []);

        public async Task SendAsync(string subject, string body, IEnumerable<string> recipientEmails, IEnumerable<(string FileName, byte[] Content)> attachments)
        {
            recipientEmails = recipientEmails.Where(IsEmail);
            attachments = attachments.Where(s => !string.IsNullOrWhiteSpace(s.FileName) && s.Content.Length > 0);

            if (!recipientEmails.Any())
            {
                return;
            }

            var exchangeService = GetExchangeService();

            var message = new EmailMessage(exchangeService)
            {
                Subject = subject,
                Body = body,
            };

            message.ToRecipients.AddRange(recipientEmails);

            foreach (var (fileName, fileContent) in attachments)
            {
                message.Attachments.AddFileAttachment(fileName, fileContent);
            }

            await message.Send();
        }

        private static ExchangeService GetExchangeService()
        {
            var exchange = new ExchangeService(ExchangeVersion.Exchange2013)
            {
                Credentials = new NetworkCredential(_userName, _password),
            };

            exchange.AutodiscoverUrl(_emailAddress);

            return exchange;
        }

        [GeneratedRegex(@"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();

        private static bool IsEmail(string? email)
            => email != null
            && EmailRegex().IsMatch(email);
    }
}
