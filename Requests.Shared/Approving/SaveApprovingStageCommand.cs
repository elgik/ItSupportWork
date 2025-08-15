using Requests.Shared.FileStorage.Dto;

namespace Requests.Shared.Approving
{
    public class SaveApprovingStageCommand
    {
        public int? Id { get; set; }

        public int? ApproverId { get; set; }

        public string? Name { get; set; }

        public bool NeedAttachment { get; set; }

        public Base64FileDto? Attachment { get; set; }

        public SaveApprovingStageCommand() { }

        public SaveApprovingStageCommand(int approverId, string name, bool needAttachment = false)
        {
            ApproverId = approverId; 
            Name = name;
            NeedAttachment = needAttachment;
        }
    }   
}