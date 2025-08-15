namespace Requests.Shared.Audit
{
    public interface IHasCreatedAt
    {
        public DateTime CreatedAt { get; set; }
    }
}
