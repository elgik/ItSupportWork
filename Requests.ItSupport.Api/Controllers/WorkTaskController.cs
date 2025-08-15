using Microsoft.AspNetCore.Mvc;
using Requests.ItSupport.Application;
using Requests.ItSupport.Application.Kanban;

namespace Requests.ItSupport.Api.Controllers
{
    public class WorkTaskController(IWorkTaskApplicationCommandService service) : ControllerBase
    {
        [HttpGet("work-tasks/{id}/card")]
        public async Task GetCardAsync(int id, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();

        [HttpPost("work-tasks/create")]
        public async Task CreateAsync(SaveKanbanTaskDto dto, CancellationToken cancellationToken = default)
            => await service.CreateAsync(dto, cancellationToken);

        [HttpPost("work-tasks/{id}/save")]
        public async Task SaveAsync(int id, [FromBody] SaveKanbanTaskDto dto, CancellationToken cancellationToken = default)
        {
            dto.TaskId = id;
            await service.UpdateAsync(dto, cancellationToken);
        }

        [HttpPost("work-tasks/{id}/move")]
        public async Task MoveTaskAsync(int id, [FromBody]MoveTaskToStageDto dto, CancellationToken cancellationToken = default)
        {
            dto.TaskId = id;
            await service.MoveToStageAsync(dto, cancellationToken);
        }

        [HttpPost("work-tasks/{id}/is-last-to-close")]
        public async Task IsLastToCloseAsync(int id, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();

        [HttpPost("work-tasls/{id}/moving-to-requester-testing-info")]
        public async Task GetInfoForMovingToRequesterTestingAsync(int id, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();
    }
}
