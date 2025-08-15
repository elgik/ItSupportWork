using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Approvings
{
    public class ApprovingCurrentStageChangedDomainEvent(int approvingId, int currentStageId) : AbstractDomainEvent
    {
        public int ApprovingId { get; set; } = approvingId;

        public int CurrentStageId { get; set; } = currentStageId;
    }
}
