namespace Requests.ItSupport.Domain.Approvings
{
    public interface IApprovingRepository
    {
        public Task<Approving> GetOrThrowAsync(int id);

        public Task CreateAsync(Approving approving);
    }
}
