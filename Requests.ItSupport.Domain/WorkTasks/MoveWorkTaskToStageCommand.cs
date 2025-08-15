using Requests.ItSupport.Domain.Kanban;
using Requests.Shared.Common;

namespace Requests.ItSupport.Domain.WorkTasks
{
    public class MoveWorkTaskToStageCommand
    {
        public KanbanStageEnum StageId { get; private set; }

        public RequestGrade? Grade {  get; private set; }

        public string? Solution { get; private set; }

        public MoveWorkTaskToStageCommand(KanbanStageEnum stageId, string? solution, GradeEnum? gradeId, string? gradeCommentary)
        {
            StageId = stageId;
            Solution = solution;

            if (gradeId.HasValue)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(gradeCommentary);
                Grade = new(gradeId.Value, gradeCommentary);
            }
        }
    }
}
