using System.Text.Json;

namespace Requests.ItSupport.Infrastructure.EventProcessing
{
    public class OutboxMessage
    {
        private static readonly JsonSerializerOptions _camelCaseOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        public int Id { get; private set; }

        public DateTime? CreatedAt { get; private set; } = DateTime.Now;

        public string Type { get; private set; }

        public string Payload { get; private set; }

        public DateTime? ProcessedAt { get; private set;} = DateTime.Now;

        public string? Error { get; private set; }

#nullable disable
        private OutboxMessage() { }
#nullable enable

        public OutboxMessage(object @event)
        {            
            Type = @event.GetType().FullName ?? throw new ArgumentException("Некорректное событие");
            Payload = JsonSerializer.Serialize(@event, @event.GetType(), _camelCaseOptions);
        }

        public void MarkProcessed()
        {
            ProcessedAt = DateTime.Now;
        }

        public void MarkError(string error)
        {
            ProcessedAt = DateTime.Now;
            Error = error;
        }
    }
}
