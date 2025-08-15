
namespace Requests.Shared.AccessOptions
{
    public interface IAccessOptionsRepository
    {
        Task<IEnumerable<AccessOptionDto>> GetAsync(int userId, IEnumerable<int>? programIds = null, bool withCaching = true);
        Task<bool> HasOptionAsync(int userId, string optionName, int programId);
    }
}