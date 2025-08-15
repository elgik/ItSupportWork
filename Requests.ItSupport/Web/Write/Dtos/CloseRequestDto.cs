using Requests.Shared.Common;

namespace Requests.ItSupport.Application.Web.Write.Dtos
{
    public class CloseRequestDto
    {
        public int Id { get; set; }

        public GradeEnum GradeId { get; set; }

        public required string GradeCommentary { get; set; }
    }
}
