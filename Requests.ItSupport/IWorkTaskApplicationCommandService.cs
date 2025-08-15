using Requests.ItSupport.Application.Kanban;

namespace Requests.ItSupport.Application
{
    public interface IWorkTaskApplicationCommandService
    {
        Task CreateAsync(SaveKanbanTaskDto dto, CancellationToken cancellationToken = default);
        Task MoveToStageAsync(MoveTaskToStageDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(SaveKanbanTaskDto dto, CancellationToken cancellationToken = default);
    }
}