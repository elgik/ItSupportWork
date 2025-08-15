using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Requests
{
    public class RequestServiceEntity : IEntity
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public IEnumerable<RequestModule> Modules { get; private set; } = [];

#nullable disable
        private RequestServiceEntity() { }
#nullable enable
    }
}
