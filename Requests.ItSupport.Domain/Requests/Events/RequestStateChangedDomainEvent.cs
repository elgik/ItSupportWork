using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Requests.Events
{
    public class RequestStateChangedDomainEvent(RequestStateEnum previousId, RequestStateEnum currentId) : AbstractDomainEvent
    {
        public RequestStateEnum PreviousId { get; set; } = previousId;

        public RequestStateEnum CurrentId { get; set; } = currentId;
    }
}
