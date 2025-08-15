namespace Requests.ItSupport.Domain.Requests.Interfaces
{
    public interface IRequestRepository
    {
        public Task<Request> GetOrThrowAsync(int id, CancellationToken cancellationToken = default);

        public Task CreateAsync(Request request, CancellationToken cancellationToken = default);

        public Task<bool> HasUnclosedAsync(int requesterId, int serviceId, CancellationToken cancellationToken = default);
    }
}
