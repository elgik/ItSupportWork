using Requests.Shared.Audit;
using Requests.Shared.Core;
using Requests.Shared.FileStorage;

namespace Requests.Shared.Email
{
    public class Email : IEntity, IHasCreateAudit
    {
        public int Id { get; private set; }

        public EmailSendingStateEnum StateId { get; private set; } = EmailSendingStateEnum.Pending;

        public string Subject { get; private set; }

        public string Body { get; private set; }

        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

        /// <summary>
        /// Почтовые адреса получателей
        /// </summary>
        public IEnumerable<string> Receivers { get; private set; } = [];

        public IEnumerable<Attachment> Attachments { get; private set; } = [];

        private Email() { }

        public Email(IEnumerable<string> receivers, string subject, string body)
        {
            Receivers = [.. receivers];
            Subject = subject;
            Body = body;
        }

        public Email(IEnumerable<string> receivers, string subject, string body, IEnumerable<Attachment> attachments)
            : this(receivers, subject, body)
        {
            Attachments = [.. attachments];
        }
    }
}
