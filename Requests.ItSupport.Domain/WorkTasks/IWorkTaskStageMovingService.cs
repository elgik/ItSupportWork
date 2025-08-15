
namespace Requests.ItSupport.Domain.WorkTasks
{
    public interface IWorkTaskStageMovingService
    {
        Task MoveToStageAsync(WorkTask task, MoveWorkTaskToStageCommand command, CancellationToken cancellationToken = default);
    }
}