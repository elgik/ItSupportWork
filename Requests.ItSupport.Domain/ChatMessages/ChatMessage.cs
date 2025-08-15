using Requests.ItSupport.Domain.Employees;
using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.ChatMessages
{
    public class ChatMessage : AggregateRoot
    {
        public int RequestId { get; set; }

        public ChatTypeEnum ChatTypeId { get; set; }

        public string? Text { get; set; }

        public int SenderId { get; set; }

        public Employee? Sender { get; set; }

        public int? AttachmentId { get; set; }

#nullable disable
        private ChatMessage() { }
#nullable enable

        public ChatMessage(int requestId, ChatTypeEnum chatTypeId, int senderId, string? text, int? attachmentId = null)
        {
            if (string.IsNullOrWhiteSpace(text) && !attachmentId.HasValue)
            {
                throw new InvalidOperationException("Для создания сообщения нужен как минимум либо текст, либо файл");
            }

            RequestId = requestId;
            ChatTypeId = chatTypeId;
            SenderId = senderId;
            Text = text;
            AttachmentId = attachmentId;
        }
    }
}
