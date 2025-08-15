using Requests.Shared;

namespace Requests.ItSupport.WorkerService
{
    public class CurrentUserRepository : ICurrentUserRepository
    {
        public string? GetEmail() => null;

        // 23570 - спец. юзер "Система Web-ERP"
        public int GetId() => 23570;
    }
}
