namespace Requests.ItSupport.Domain.Requests.Interfaces
{
    public interface IRequestModuleRepository
    {
        public Task<RequestModule> GetOrThrowAsync(int id);
    }
}
