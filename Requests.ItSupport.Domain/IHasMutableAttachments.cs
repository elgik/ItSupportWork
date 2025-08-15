namespace Requests.ItSupport.Domain
{
    public interface IHasMutableAttachments
    {
        IReadOnlyCollection<int> AttachmentIds { get; }

        void AddAttachmentId(int attachmentId);

        void RemoveAttachmentId(int attachmentId);
    }
}
