using Requests.ItSupport.Domain.Kanban;
using Requests.Shared.Common;

namespace Requests.ItSupport.Application.Kanban
{
    public class MoveTaskToStageDto
    {
        public required int TaskId { get; set; }

        public required KanbanStageEnum StageId { get; set; }

        public GradeEnum? GradeId { get; set; }

        public string? GradeCommentary { get; set; }

        public string? Solution { get; set; }
    }
}
