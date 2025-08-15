namespace Requests.WorkerService
{
    public class CurrentUserRepository : Shared.ICurrentUserRepository
    {
        public string? GetEmail() => null;

        // 23570 - спец. юзер "Система Web-ERP"
        public int GetId() => 23570;
    }
}
