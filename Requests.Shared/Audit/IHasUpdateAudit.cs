namespace Requests.Shared.Audit
{
    public interface IHasUpdateAudit
    {
        public int UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
