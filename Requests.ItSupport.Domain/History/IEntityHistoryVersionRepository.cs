using Requests.Shared.History;

namespace Requests.ItSupport.Domain.History
{
    public interface IEntityHistoryVersionRepository
    {
        Task CreateAsync(EntityHistoryVersion version);

        Task<EntityHistoryVersion> GetLastByEntityIdAsync(int entityId);
    }
}
