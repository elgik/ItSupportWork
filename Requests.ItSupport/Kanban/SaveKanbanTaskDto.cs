using Requests.ItSupport.Domain.Kanban;
using Requests.Shared.Common;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Kanban
{
    public class SaveKanbanTaskDto
    {
        public int? TaskId { get; set; }

        public int? RequestId { get; set; }

        public int? AnalystId { get; set; }

        public string? Description { get; set; }

        public ComplexityEnum? ComplexityId { get; set; }

        public string? ExpectedResult { get; set; }

        public int? EstimatedEffortInHours { get; set; }

        public int? DeveloperId { get; set; }

        public DateTime? AnalystWorkBeginDate { get; set; }

        public DateTime? PlannedCompletionDate { get; set; }

        public DateTime? FactWorkBeginDate { get; set; }

        public DateTime? FactWorkEndDate { get; set; }

        public int? TesterId { get; set; }

        public IEnumerable<string> Tags { get; set; } = [];

        public ImportanceEnum? ImportanceId { get; set; }

        public IEnumerable<AttachmentChangeDto> Attachments { get; set; } = [];
    }
}
