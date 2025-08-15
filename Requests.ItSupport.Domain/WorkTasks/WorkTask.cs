using Requests.ItSupport.Domain.Kanban;
using Requests.ItSupport.Domain.Requests;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.ItSupport.Domain.WorkTasks.Events;
using Requests.Shared.Audit;
using Requests.Shared.Common;
using Requests.Shared.Core;
using Requests.Shared.FileStorage;

namespace Requests.ItSupport.Domain.WorkTasks
{
    public class WorkTask : AggregateRoot, IHasCreateAudit, IHasUpdateAudit, IHasMutableAttachments
    {
        public int ChildNumber { get; private set; }

        public int RequestId { get; private set; }

        public ImportanceEnum? ImportanceId { get; private set; }

        public ComplexityEnum? ComplexityId { get; private set; }

        public string? Description { get; private set; }

        public KanbanStageEnum StageId { get; private set; } = KanbanStageEnum.TaskList;

        public KanbanStateEnum KanbanStateId { get; private set; } = KanbanStateEnum.WorkInProgress;

        public int? AnalystId { get; private set; }

        /// <summary>
        /// Начало работы аналитика по данной задаче.
        /// </summary>
        public DateTime? AnalystWorkBeginAt { get; private set; }

        /// <summary>
        /// Плановая дата завершения
        /// </summary>
        public DateTime? PlannedCompletionDate { get; private set; }

        /// <summary>
        /// Фактическое начало работы над задачей разработчиком
        /// </summary>
        public DateTime? FactWorkBeginDate { get; private set; }

        /// <summary>
        /// Фактический конец работы над задачей разработчиком
        /// </summary>
        public DateTime? FactWorkEndDate { get; private set; }

        /// <summary>
        /// Трудоёмкость задачи в часах
        /// </summary>
        public int? EstimatedEffortInHours { get; private set; }

        /// <summary>
        /// Id разработчика (КРОСТ..reg_Сотрудники)
        /// </summary>
        public int? DeveloperId { get; private set; }

        /// <summary>
        /// Id тестировщика (КРОСТ..reg_Сотрудники)
        /// </summary>
        public int? TesterId { get; private set; }

        /// <summary>
        /// Результат, ожидаемый при выполнения задачи
        /// </summary>
        public string? ExpectedResult { get; private set; }

        public IEnumerable<string> Tags { get; private set; } = [];

        private readonly List<int> _attachmentIds = new();
        public IReadOnlyCollection<int> AttachmentIds => _attachmentIds.AsReadOnly();

        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Request? Request { get; private set; }
        public IReadOnlyCollection<Attachment> Attachments { get; private set; } = [];

#nullable disable
        private WorkTask() { }
#nullable enable

        internal WorkTask(Request request, int childNumber)
        {
            RequestId = request.Id;
            ChildNumber = childNumber;
            AnalystId = request.AnalystId;
            ComplexityId = request.ComplexityId;
            Description = request.Description;
            Tags = [.. request.Tags];
        }

        public void AddAttachmentId(int attachmentId)
        {
            if (!_attachmentIds.Contains(attachmentId))
            {
                _attachmentIds.Add(attachmentId);
            }
        }

        public void RemoveAttachmentId(int attachmentId) 
            => _attachmentIds.Remove(attachmentId);

        internal void MoveToAnalystTesting()
        {
            if (StageId < KanbanStageEnum.AnalystTesting)
            {
                AddDomainEvent(new RaisedToStageAnalystTestingEvent(Id));
            }
            else if (StageId > KanbanStageEnum.AnalystTesting)
            {
                AddDomainEvent(new ReturnedToStageAnalystTestingEvent(Id));
            }

            StageId = KanbanStageEnum.AnalystTesting;
        }

        internal void MoveToCompletedOnClosingFromJournal(int whoCompletesId)
        {
            TesterId ??= whoCompletesId;
            StageId = KanbanStageEnum.Completed;
        }

        public void UpdateFromKanban(
            int? analystId,
            string? description,
            ComplexityEnum? complexityId,
            string? expectedResult,
            int? estimatedEffortInHours,
            int? developerId,
            DateTime? analystWorkBeginAt,
            DateTime? plannedCompletionDate,
            DateTime? factWorkBeginDate,
            DateTime? factWorkEndDate,
            int? testerId,
            IEnumerable<string> tags,
            ImportanceEnum? importanceId
            )
        {
            if (StageId is not (KanbanStageEnum.RequesterTesting or KanbanStageEnum.Completed))
            {
                ComplexityId = complexityId;
                ImportanceId = importanceId;
                AnalystId = analystId;
            }
            
            Description = description;
            ExpectedResult = expectedResult;
            EstimatedEffortInHours = estimatedEffortInHours;
            DeveloperId = developerId;
            AnalystWorkBeginAt = analystWorkBeginAt;
            PlannedCompletionDate = plannedCompletionDate;
            FactWorkBeginDate = factWorkBeginDate;
            FactWorkEndDate = factWorkEndDate;
            TesterId = testerId;
            Tags = tags;
        }

        internal void MoveToStage(KanbanStageEnum stage)
        {
            var validForMoving = GetKanbanStageChangeValidations(stage)
                .All(s => s);

            if (!validForMoving)
            {
                throw new InvalidOperationException("Некорректные данные или неподдерживаемый переход");
            }

            StageId = stage;
        }

        private IEnumerable<bool> GetKanbanStageChangeValidations(KanbanStageEnum stage)
        {
            yield return stage is not (KanbanStageEnum.Idea or KanbanStageEnum.TicketList);

            if (stage >= KanbanStageEnum.TaskList)
            {
                yield return !string.IsNullOrWhiteSpace(Description);
            }

            if (stage >= KanbanStageEnum.TaskAnalysis)
            {
                yield return AnalystWorkBeginAt.HasValue;
            }

            if (stage >= KanbanStageEnum.Development)
            {
                yield return !string.IsNullOrWhiteSpace(ExpectedResult);
                yield return DeveloperId.HasValue;
                yield return PlannedCompletionDate.HasValue;
            }

            if (stage >= KanbanStageEnum.AnalystTesting)
            {
                yield return FactWorkBeginDate.HasValue;
                yield return FactWorkEndDate.HasValue;
            }
        }
    }
}
