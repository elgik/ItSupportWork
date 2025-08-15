namespace Requests.Shared.Core
{
    public class AggregateRoot : Entity
    {
        private readonly List<AbstractDomainEvent> _domainEvents = [];

        public IReadOnlyCollection<AbstractDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void AddDomainEvent(AbstractDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
