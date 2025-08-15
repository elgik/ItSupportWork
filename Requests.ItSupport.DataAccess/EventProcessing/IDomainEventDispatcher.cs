using Requests.Shared.Core;

namespace Requests.ItSupport.Infrastructure.EventProcessing
{
    public interface IDomainEventDispatcher
    {
        Task DispatchAsync(AbstractDomainEvent domainEvent, CancellationToken cancellationToken = default);
    }
}
