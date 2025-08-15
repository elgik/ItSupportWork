using Microsoft.AspNetCore.Mvc;

namespace Requests.ItSupport.Api.Controllers
{
    public class RequestCommonController : ControllerBase
    {
        [HttpPost("requests/{id}/approve")]
        public async Task ApproveAsync(int id)
            => throw new NotImplementedException();

        [HttpPost("requests/{id}/disapprove")]
        public async Task DisapproveAsync(int id)
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/history")]
        public async Task GetHistoryAsync(int id)
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/requester-chat/messages")]
        public async Task GetRequesterChatMessagesAsync(int id)
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/requester-chat/send")]
        public async Task SendRequesterChatMessageAsync(int id)
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/comments-chat/messages")]
        public async Task GetCommentsChatMessagesAsync(int id)
            => throw new NotImplementedException();

        [HttpGet("requests/{id}/comments-chat/send")]
        public async Task SendCommentsChatMessageAsync(int id)
            => throw new NotImplementedException();
    }
}
