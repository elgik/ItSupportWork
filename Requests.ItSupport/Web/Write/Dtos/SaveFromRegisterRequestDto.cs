using Requests.ItSupport.Domain;
using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared.Common;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Web.Write.Dtos
{
    public class SaveFromRegisterRequestDto
    {
        public required int Id { get; set; }

        public int? RequesterId { get; set; }

        public int? ObjectId { get; set; }

        public RequestTypeEnum? RequestTypeId { get; set; }

        public ImportanceEnum? ImportanceId { get; set; }

        public int? ServiceId { get; set; }

        public int? ModuleId { get; set; }

        public string? Subject { get; set; }

        public string? Description { get; set; }

        public bool? IsWithoutSpecification { get; set; }

        public int? SupervisorId { get; set; }

        public string? SignaturePassword { get; set; }

        public int? CopyAccessFromEmployeeId { get; set; }

        public bool WithExecutorChange { get; set; }

        public EmployeeOrGroup? Executor { get; set; }

        /// <summary>
        /// Файлы заявки
        /// </summary>
        public IEnumerable<AttachmentChangeDto> Attachments { get; set; } = [];

        public IEnumerable<SaveApprovingStageCommand> Stages { get; set; } = [];
    }
}
