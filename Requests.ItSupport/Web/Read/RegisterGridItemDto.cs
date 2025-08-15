using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared.Common;

namespace Requests.ItSupport.Application.Web.Read
{
    public class RegisterGridItemDto
    {
        public int Id { get; set; }

        public int StateId { get; set; }

        public int Number { get; set; }

        public DateTime RequestDate { get; set; }

        public int? ServiceId { get; set; }

        public string? ServiceName { get; set; }

        public string? ModuleName { get; set; }

        public string? Subject { get; set; }

        public string? Description { get; set; }

        public string? RequesterDepartment { get; set; }

        public string? RequesterName { get; set; }

        public string? ObjectName { get; set; }

        public RequestTypeEnum? RequestTypeId { get; set; }

        public ImportanceEnum? ImportanceId { get; set; }

        public bool ExecutorIsGroup { get; set; }

        public string? ExecutorName { get; set; }

        public DateTime? WorkStartDate { get; set; }

        public DateTime? WorkEndDate { get; set; }

        public string? UpdatedByName { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsKanbanTicket { get; set; }

        public bool AreMessagesExist { get; set; }

        public bool? IsSpecificationPrinted { get; set; }

        public string? ExecutionCommentary { get; set; }

        public GradeEnum? GradeId { get; set; }

        public string? GradeCommentary { get; set; }

        public bool IsDecomposedInKanban { get; set; }

        public DateTime? CompletedAt { get; set; }

        public bool IsArchived { get; set; }
    }
}
