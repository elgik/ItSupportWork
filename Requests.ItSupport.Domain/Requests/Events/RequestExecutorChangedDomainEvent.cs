using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Requests.Events
{
    public class RequestExecutorChangedDomainEvent(int requestId, EmployeeOrGroup? newExecutor) : AbstractDomainEvent
    {
        public int RequestId { get; set; } = requestId;

        public EmployeeOrGroup? NewExecutor { get; set; } = newExecutor;
    }
}
