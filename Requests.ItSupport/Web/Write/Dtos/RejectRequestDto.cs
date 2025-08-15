namespace Requests.ItSupport.Application.Web.Write.Dtos
{
    public class RejectRequestDto
    {
        public required int RequestId { get; set; }

        public required string RejectionCommentary { get; set; }
    }
}
