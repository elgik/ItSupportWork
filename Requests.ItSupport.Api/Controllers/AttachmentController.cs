using Microsoft.AspNetCore.Mvc;

namespace Requests.ItSupport.Api.Controllers
{
    public class AttachmentController : ControllerBase
    {
        [HttpGet("attachments/{id}")]
        public async Task<IFileHttpResult> GetAsync(int id)
            => throw new NotImplementedException();
    }
}
