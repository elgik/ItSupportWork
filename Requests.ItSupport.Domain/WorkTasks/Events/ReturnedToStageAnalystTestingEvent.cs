using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.WorkTasks.Events
{
    public class ReturnedToStageAnalystTestingEvent(int workTaskId) : AbstractDomainEvent
    {
        public int WorkTaskId { get; set; } = workTaskId;
    }
}
