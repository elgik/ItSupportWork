using Microsoft.AspNetCore.Mvc;

namespace Requests.ItSupport.Api.Controllers
{
    public class KanbanController : ControllerBase
    {
        [HttpGet("kanban/init-data")]
        public async Task GetInitDataAsync()
            => throw new NotImplementedException();

        [HttpGet("kanban/cards")]
        public async Task GetCardsAsync(string filter)
            => throw new NotImplementedException();
    }
}
