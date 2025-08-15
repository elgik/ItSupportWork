namespace Requests.ItSupport.Domain.ChatMessages
{
    public interface IChatMessageRepository
    {
        public Task CreateAsync(ChatMessage chatMessage);
    }
}
