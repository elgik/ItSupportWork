namespace Requests.ItSupport.Application.Approvings
{
    public class ChangeApprovingStageStateDto
    {
        public required int RequestId { get; set; }

        public required string Password { get; set; }

        public string? RejectionCommentary { get; set; }
    }
}
