namespace Requests.ItSupport.Domain.Requests.Interfaces
{
    public interface IRequestServiceRepository
    {
        public Task<RequestServiceEntity> GetOrThrowAsync(int id);
    }
}
