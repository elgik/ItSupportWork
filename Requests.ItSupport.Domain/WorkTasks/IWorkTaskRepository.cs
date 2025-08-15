namespace Requests.ItSupport.Domain.WorkTasks
{
    public interface IWorkTaskRepository
    {
        public Task<WorkTask> GetOrThrowAsync(int id, CancellationToken cancellationToken = default);

        public Task<IEnumerable<WorkTask>> GetByRequestIdAsync(int requestId, CancellationToken cancellationToken = default);

        public Task CreateAsync(WorkTask workTask, CancellationToken cancellationToken = default);
    }
}
