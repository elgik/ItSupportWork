namespace Requests.Shared.Core
{
    public abstract class AbstractDomainEvent
    {
        public DateTime OccuredOn { get; set; } = DateTime.Now;
    }
}
