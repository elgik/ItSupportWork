using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Requests
{
    public class RequestModule : IEntity
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public RequestServiceEntity Service { get; private set; }

#nullable disable
        private RequestModule() { }
#nullable enable
    }
}
