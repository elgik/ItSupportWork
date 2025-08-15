using Requests.Shared.Audit;
using Requests.Shared.Core;

namespace Requests.Shared.History
{
    public sealed class EntityHistoryVersion : IEntity, IHasCreateAudit
    {
        public int Id { get; set; }

        public int EntityId { get; set; }

        public string EntityType { get; set; }

        public string EntitySerialized { get; set; }

        public string OperationName { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

#nullable disable
        private EntityHistoryVersion() { }
#nullable enable

        public EntityHistoryVersion(IEntity entity, string entitySerialized, string operationName)
        {
            EntityId = entity.Id;
            EntityType = entity.GetType().Name;
            EntitySerialized = entitySerialized;
            OperationName = operationName;
        }
    }
}
