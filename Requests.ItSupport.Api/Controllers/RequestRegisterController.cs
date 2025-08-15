using Microsoft.AspNetCore.Mvc;
using Requests.ItSupport.Application;
using Requests.ItSupport.Application.Web.Write.Dtos;

namespace Requests.ItSupport.Api.Controllers
{
    public class RequestRegisterController(IRequestApplicationCommandService commandService) : ControllerBase
    {
        [HttpPost("requests/register-data-grid/post-query-items")]
        public async Task PostQueryRegisterDataGridItemsAsync()
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/register-card")]
        public async Task GetCardAsync(int id)
            => throw new NotImplementedException();

        [HttpPost("requests/{id}/save-from-register")]
        public async Task SaveFromRegisterAsync(int id, [FromBody] SaveFromRegisterRequestDto dto)
        {
            dto.Id = id;
            await commandService.SaveFromRegisterAsync(dto);
        }

        [HttpPost("requests/{id}/take-to-work")]
        public async Task TakeToWorkAsync(int id)
            => await commandService.TakeToWorkAsync(id);

        [HttpPost("requests/{id}/complete")]
        public async Task CompleteAsync(int id, [FromBody] CompleteRequestDto dto)
        {
            dto.Id = id;
            await commandService.CompleteAsync(dto);
        }

        [HttpPost("requests/{id}/reject-from-register")]
        public async Task RejectAsync(int id, [FromBody] RejectRequestDto dto)
        {
            dto.RequestId = id;
            await commandService.RejectAsync(dto);
        }
    }
}
