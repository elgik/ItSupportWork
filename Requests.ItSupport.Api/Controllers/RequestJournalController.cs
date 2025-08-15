using Microsoft.AspNetCore.Mvc;
using Requests.ItSupport.Application;
using Requests.ItSupport.Application.Web.Write.Dtos;

namespace Requests.ItSupport.Api.Controllers
{
    public class RequestJournalController(IRequestApplicationCommandService commandService) : ControllerBase
    {
        [HttpGet("requests/journal-important-grid/items")]
        public async Task GetImportantGridItemsAsync()
            => throw new NotImplementedException();

        [HttpGet("requests/journal-important-grid/count")]
        public async Task GetImportantGridItemsCountAsync()
            => throw new NotImplementedException();

        [HttpGet("requests/unclosed-count")]
        public async Task GetUnclosedRequestsAsync()
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/journal-card")]
        public async Task GetJournalCardAsync(int id)
            => throw new NotImplementedException();

        [HttpPost("requests/create")]
        public async Task CreateAsync(SaveFromJournalRequestDto dto)
            => await commandService.SaveFromJournalAsync(dto);

        [HttpPost("requests/{id}/save-from-journal")]
        public async Task SaveFromJournalAsync(int id, [FromBody] SaveFromJournalRequestDto dto)
        {
            dto.Id = id;
            await commandService.SaveFromJournalAsync(dto);
        }

        [HttpPost("requests/{id}/send")]
        public async Task SendAsync(int id, [FromBody] SendRequestDto dto)
        {
            dto.Id = id;
            await commandService.SendFromJournalAsync(dto);
        }

        [HttpPost("requests/{id}/close")]
        public async Task CloseAsync(int id, [FromBody] CloseRequestDto dto)
        {
            dto.Id = id;
            await commandService.CloseAsync(dto);
        }

        [HttpPost("requests/{id}/move-to-archive")]
        public async Task MoveToArchivedAsync(int id)
            => await commandService.MoveToArchiveAsync(id);

        [HttpPost("requests/{id}/edit")]
        public async Task EditAsync(int id)
            => await commandService.EditAsync(id);

        [HttpPost("requests/{id}/return-to-work")]
        public async Task ReturnToWorkAsync(int id, [FromBody] ReturnRequestDto dto)
        {
            dto.RequestId = id;
            await commandService.ReturnAsync(dto);
        }

        [HttpPost("requests/mass-close")]
        public async Task MassCloseAsync()
            => throw new NotImplementedException();

        [HttpPost("requests/mass-approve")]
        public async Task MassApproveAsync()
            => throw new NotImplementedException();

        [HttpPost("requests/mass-disapprove")]
        public async Task MassDisapproveAsync()
            => throw new NotImplementedException();
    }
}
