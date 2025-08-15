using Microsoft.AspNetCore.Mvc;

namespace Requests.ItSupport.Api.Controllers
{
    public class RequestKanbanController : ControllerBase
    {
        [HttpGet("requests/{id}/kanban-card")]
        public async Task GetAsync(int id)
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/save-from-kanban")]
        public async Task SaveAsync(int id)
            => throw new NotImplementedException();

        [HttpPost("requests/{id}/move-to-stage")]
        public async Task MoveAsync(int id)
            => throw new NotImplementedException();

        [HttpPost("requests/{id}/move-to-tasks")]
        public async Task MoveToTasksAsync(int id)
            => throw new NotImplementedException();

        [HttpPost("requests/{id}/reject-from-kanban")]
        public async Task RejectAsync()
            => throw new NotImplementedException();
    }
}
