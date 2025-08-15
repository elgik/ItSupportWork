using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared.Common;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Web.Read
{
    public class JournalCardDto
    {
        public int? Id { get; set; }
        public int Number { get; set; }
        public DateTime CreatedAt { get; set; }
        public RequestStateEnum StateId { get; set; }
        public RequestTypeEnum? RequestTypeId { get; set; }
        public ImportanceEnum? ImportanceId { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public int CreatedById { get; set; }
        public int? RequesterId { get; set; }
        public int? ObjectId { get; set; }
        public int? ServiceId { get; set; }
        public int? ModuleId { get; set; }
        public int? CopyAccessFromEmployeeId { get; set; }
        public bool? IsWithoutSpecification { get; set; }        
        public string? ExecutionCommentary { get; set; }
        public EmployeeOrGroupDto? Executor { get; set; }
        public bool IsArchived { get; set; }
        public DateTime? PlannedCompletionDate { get; set; }

        public ApprovingStateEnum? ApprovingStateId { get; set; }

        public IEnumerable<FileInfoForClientDto> Attachments { get; set; } = [];

        public IEnumerable<ApprovingStageWebDto> ApprovingStages { get; set; } = [];
    }
}
