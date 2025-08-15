namespace Requests.ItSupport.Domain.Requests.Interfaces
{
    public interface IRequestNumberProvider
    {
        public Task<int> GetNextUniqueAsync();
    }
}
