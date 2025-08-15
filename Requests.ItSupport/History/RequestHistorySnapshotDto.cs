using Requests.ItSupport.Domain;
using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.Requests;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared.Common;
using Requests.Shared.FileStorage;

namespace Requests.ItSupport.Application.History
{
    public class RequestHistorySnapshotDto
    {
        public int? RequesterId { get; set; }
        public int? ObjectId { get; set; }
        public int? ImportanceId { get; set; }
        public int? ServiceId { get; set; }
        public RequestTypeEnum? RequestTypeId { get; set; }
        public string? SubjectId { get; set; }
        public string? Description { get; set; }
        public int? RequesterSupervisorId { get; set; }
        public string? ExecutionCommentary { get; set; }
        public GradeEnum? GradeId { get; set; }
        public string? GradeCommentary { get; set; }
        public EmployeeOrGroupHistorySnapshotDto? Executor { get; set; }
        public IEnumerable<AttachmentHistorySnapshotDto> Attachments { get; set; } = [];
        public IEnumerable<ApprovingStageHistorySnapshotDto> ApprovingStages { get; set; } = [];

        public static readonly Dictionary<string, string> PropertyTranslations = new()
        {
            { nameof(RequesterId), "Заявитель" },
            { nameof(ObjectId), "Объект" },
            { nameof(ServiceId), "Сервис" },
            { nameof(SubjectId), "Тема" },
            { nameof(RequestTypeId), "Тип заявки" },
            { nameof(Description), "Комментарий" },
            { nameof(RequesterSupervisorId), "Руководитель заявителя" },
            { nameof(ExecutionCommentary), "Комментарий исполнения" },
            { nameof(GradeId), "Оценка" },
            { nameof(GradeCommentary), "Комментарий оценки" },
        };

        public RequestHistorySnapshotDto(Request request, Approving? currentApproving, IEnumerable<Attachment> attachments)
        {
            RequesterId = request.RequesterId;
            ObjectId = request.ObjectId;
            ServiceId = request.Service?.Id;
            SubjectId = request.Subject;
            RequestTypeId = request.RequestTypeId;
            Description = request.Description;
            RequesterSupervisorId = request.RequesterSupervisorId;
            ExecutionCommentary = request.ExecutionCommentary;
            GradeId = request.Grade?.Id;
            GradeCommentary = request.Grade?.Commentary;
            Executor = request.Executor != null 
                ? new EmployeeOrGroupHistorySnapshotDto(request.Executor)
                : null;
            Attachments = attachments.Select(attachment => new AttachmentHistorySnapshotDto(attachment));
            ApprovingStages = (currentApproving?.Stages ?? [])
                .Select(s => new ApprovingStageHistorySnapshotDto(s));
        }
    }

    // TODO: Слепки shared типов нужно переиспользовать - вынести в shared
    public class EmployeeOrGroupHistorySnapshotDto
    {
        public int Id { get; set; }

        public EmployeeOrGroupTypeEnum TypeId { get; set; }

        public EmployeeOrGroupHistorySnapshotDto(EmployeeOrGroup executor)
        {
            Id = executor switch
            {
                { TypeId: EmployeeOrGroupTypeEnum.Employee, EmployeeId: not null } => executor.EmployeeId.Value,
                { TypeId: EmployeeOrGroupTypeEnum.Group, GroupId: not null } => executor.GroupId.Value,
                _ => default,
            };

            TypeId = executor.TypeId;
        }
    }

    public class AttachmentHistorySnapshotDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public AttachmentHistorySnapshotDto() { }

        public AttachmentHistorySnapshotDto(Attachment attachment)
        {
            Id = attachment.Id;
            Name = attachment.Name;
        }
    }

    public class ApprovingStageHistorySnapshotDto
    {
        public int Id { get; set; }

        public EmployeeOrGroupHistorySnapshotDto Approver { get; set; }

        public int Order { get; set; }

        public AttachmentHistorySnapshotDto? Attachment { get; set; }

        public ApprovingStageHistorySnapshotDto(ApprovingStage stage)
        {
            Id = stage.Id;
            Approver = new(stage.Approver);
            Order = stage.Order;
            Attachment = stage.Attachment != null
                ? new(stage.Attachment)
                : null;
        }
    }
}
