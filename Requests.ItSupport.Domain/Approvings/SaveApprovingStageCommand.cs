namespace Requests.ItSupport.Domain.Approvings
{
    public class SaveApprovingStageCommand(EmployeeOrGroup approver, string name, bool needAttachment = false)
    {
        public int? Id { get; set; }

        public EmployeeOrGroup Approver { get; set; } = approver;

        public string? Name { get; set; } = name;

        public bool NeedAttachment { get; set; } = needAttachment;

        public int? AttachmentId { get; set; }
    }
}
