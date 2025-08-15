using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Web.Write.Dtos
{
    public class ReturnRequestDto
    {
        public required int RequestId { get; set; }

        public required ItSupportReturnRequestInfoDto Info { get; set; }
    }

    public class ItSupportReturnRequestInfoDto
    {
        public required string Commentary { get; set; }

        public Base64FileDto? Attachment { get; set; }
    }
}
