using Requests.ItSupport.Application.Kanban;
using Requests.ItSupport.Domain.Attachments;
using Requests.ItSupport.Domain.Requests.Interfaces;
using Requests.ItSupport.Domain.WorkTasks;
using Requests.ItSupport.Infrastructure;

namespace Requests.ItSupport.Application
{
    public class WorkTaskApplicationCommandService(
        ItSupportDbContext dbContext,
        IWorkTaskRepository taskRepository,
        IRequestRepository requestRepository,
        IAttachmentsMutationService attachmentsMutationService,
        IWorkTaskStageMovingService taskStageMovingService) : IWorkTaskApplicationCommandService
    {
        public async Task CreateAsync(SaveKanbanTaskDto dto, CancellationToken cancellationToken = default)
        {
            if (!dto.RequestId.HasValue)
            {
                throw new ArgumentException(nameof(dto.RequestId));
            }

            var request = await requestRepository.GetOrThrowAsync(dto.RequestId.Value, cancellationToken);

            var task = request.MakeNewTask();
            await taskRepository.CreateAsync(task, cancellationToken);

            await UpdateTaskPrivateAsync(task, dto, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(SaveKanbanTaskDto dto, CancellationToken cancellationToken = default)
        {
            if (!dto.TaskId.HasValue)
            {
                throw new ArgumentException(nameof(dto.TaskId));
            }

            var task = await taskRepository.GetOrThrowAsync(dto.TaskId.Value, cancellationToken);

            await UpdateTaskPrivateAsync(task, dto, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task MoveToStageAsync(MoveTaskToStageDto dto, CancellationToken cancellationToken = default)
        {
            var task = await taskRepository.GetOrThrowAsync(dto.TaskId, cancellationToken);

            await taskStageMovingService.MoveToStageAsync(task, new(dto.StageId, dto.Solution, dto.GradeId, dto.GradeCommentary), cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task UpdateTaskPrivateAsync(WorkTask task, SaveKanbanTaskDto dto, CancellationToken cancellationToken = default)
        {
            task.UpdateFromKanban(
                dto.AnalystId,
                dto.Description,
                dto.ComplexityId,
                dto.ExpectedResult,
                dto.EstimatedEffortInHours,
                dto.DeveloperId,
                dto.AnalystWorkBeginDate,
                dto.PlannedCompletionDate,
                dto.FactWorkBeginDate,
                dto.FactWorkEndDate,
                dto.TesterId,
                dto.Tags,
                dto.ImportanceId);

            await attachmentsMutationService.UpdateAsync(task, dto.Attachments, cancellationToken);
        }
    }
}
