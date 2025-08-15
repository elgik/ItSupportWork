namespace Requests.ItSupport.Application.Web.Write.Dtos
{
    public class SendRequestDto
    {
        public required int Id { get; set; }

        public string? RequesterSupervisorPassword { get; set; }
    }
}
