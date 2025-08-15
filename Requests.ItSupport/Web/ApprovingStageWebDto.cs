using Requests.ItSupport.Domain.Approvings;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Web
{
    public class ApprovingStageWebDto
    {
        public int? Id { get; set; }

        public required string Name { get; set; }

        public required EmployeeOrGroupDto Approver { get; set; }

        public ApprovingStageStateEnum StateId { get; set; }

        public int Order { get; set; }

        public bool NeedAttachment { get; set; }

        public bool IsCurrentStage { get; set; } = false;

        public Base64FileDto? Attachment { get; set; }
    }
}
