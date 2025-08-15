using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared.Common;

namespace Requests.ItSupport.Domain.Requests.Commands
{
    public class UpdateRequestFromRegisterCommand
    {
        public int? RequesterId { get; set; }
        public int? ObjectId { get; set; }
        public RequestTypeEnum? RequestTypeId { get; set; }
        public ImportanceEnum? ImportanceId { get; set; }
        public RequestServiceEntity? Service { get; set; }
        public RequestModule? Module { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public bool? IsWithoutSpecification { get; set; }
        public int? RequesterSupervisorId { get; set; }
        public int? CopyAccessFromEmployeeId { get; set; }
        public EmployeeOrGroup? Executor { get; set; }
        public IEnumerable<SaveApprovingStageCommand> ApprovingStages { get; set; } = [];
    }
}
