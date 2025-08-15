using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.ChatMessages;
using Requests.ItSupport.Domain.Employees;
using Requests.ItSupport.Domain.Kanban;
using Requests.ItSupport.Domain.KrostObjects;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.ItSupport.Domain.Requests.Events;
using Requests.ItSupport.Domain.Requests.Interfaces;
using Requests.ItSupport.Domain.WorkTasks;
using Requests.Shared.Audit;
using Requests.Shared.Common;
using Requests.Shared.Core;
using Requests.Shared.FileStorage;

namespace Requests.ItSupport.Domain.Requests
{
    public class Request : AggregateRoot, IHasCreateAudit, IHasUpdateAudit, IHasMutableAttachments
    {
        public int Number { get; private set; }

        public DateTime RequestDate { get; private set; } = DateTime.Now;

        public RequestStateEnum StateId { get; private set; } = RequestStateEnum.Draft;

        public bool IsArchived { get; private set; }

        public string? Subject { get; private set; }

        public string? Description { get; private set; }

        public int? RequesterId { get; private set; }

        public int? ObjectId { get; private set; }

        public RequestTypeEnum? RequestTypeId { get; private set; }

        public ImportanceEnum? ImportanceId { get; private set; }

        public RequestServiceEntity? Service { get; private set; }

        public RequestModule? Module { get; private set; }

        public bool? IsWithoutSpecification { get; private set; }

        public int? RequesterSupervisorId { get; private set; }

        public RequestGrade? Grade { get; private set; }

        public string? ExecutionCommentary { get; private set; }

        public DateTime? CompletedAt { get; private set; }

        public bool IsSpecificationPrinted { get; set; }

        public int? CopyAccessFromEmployeeId { get; private set; }

        public DateTime? PlannedCompletionDate { get; private set; }

        public EmployeeOrGroup? Executor { get; private set; }

        public int? CurrentApprovingId { get; private set; }

        private readonly List<int> _attachmentIds = new();
        public IReadOnlyCollection<int> AttachmentIds => _attachmentIds.AsReadOnly();

        private readonly List<int> _taskIds = new();
        public IReadOnlyCollection<int> TaskIds => _taskIds.AsReadOnly();

        public ComplexityEnum? ComplexityId { get; private set; }

        public int? AnalystId { get; private set; }

        // TODO: Когда мы меняем сервис - мы должны инициализировать здесь stageId
        public KanbanStageEnum? StageId { get; private set; }

        public KanbanStateEnum? KanbanStateId { get; private set; }

        public IEnumerable<string> Tags { get; private set; } = [];

        public bool HasBeenInWorkPreviously { get; private set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Только для запросов, в командах не поднимаются
        public Employee? Requester { get; private set; }
        public KrostObject? Object { get; private set; }
        public Approving? CurrentApproving { get; private set; }

        // TODO: Я думаю, надо вернуть эту коллекцию. Для отдельного агрегата как будто маловато будет, нет смысла не грузить
        public IReadOnlyCollection<Attachment> Attachments { get; private set; } = [];
        public IReadOnlyCollection<WorkTask> Tasks { get; private set; } = [];
        public IReadOnlyCollection<ChatMessage> Messages { get; private set; } = [];

        public Employee? UpdatedByEmployee { get; private set; }

        private Request() { }

        internal Request(int number)
        {
            Number = number;
        }

        public void MoveToArchived()
        {
            if (StateId != RequestStateEnum.Draft || HasBeenInWorkPreviously)
            {
                throw new InvalidOperationException("Некорректное состояние");
            }

            IsArchived = true;
        }

        public void Edit(int whoEditsId)
        {
            if (RequesterId != whoEditsId && CreatedBy != whoEditsId)
            {
                throw new InvalidOperationException("Недостаточно прав для редактирования");
            }

            if (StateId is not (RequestStateEnum.Sent or RequestStateEnum.OnApproving) || HasBeenInWorkPreviously)
            {
                throw new InvalidOperationException("Некорректное состояние");
            }

            SetStateId(RequestStateEnum.Draft);
        }

        public static async Task<Request> CreateAsync(IRequestNumberProvider requestNumberProvider)
        {
            var number = await requestNumberProvider.GetNextUniqueAsync();
            return new(number);
        }

        public bool IsSpecificationRequest
            => Service?.Id is RequestServiceKnownIds.ERP or RequestServiceKnownIds.ONE_S
            && IsWithoutSpecification is null or false;

        public bool IsKanbanRequest => Service?.Id is RequestServiceKnownIds.ERP
            or RequestServiceKnownIds.ONE_S;

        public bool IsDataValidForSending()
        {
            var basicFieldsValid = !IsArchived
                && !string.IsNullOrWhiteSpace(Subject)
                && !string.IsNullOrWhiteSpace(Description)
                && RequesterId.HasValue
                && ObjectId.HasValue
                && RequestTypeId != null
                && ImportanceId != null
                && Service != null
                && Module != null
                && Module.Service.Id == Service.Id;

            var validRequesterSupervisorId = !IsSpecificationRequest
                || RequesterSupervisorId.HasValue;

            return basicFieldsValid && validRequesterSupervisorId;
        }

        public void SetGeneralDataFromJournal(
            int? requesterId,
            int? objectId,
            RequestTypeEnum? requestTypeId,
            ImportanceEnum? importanceId,
            string? subject,
            string? description,
            bool? isWithoutSpecification,
            int? requesterSupervisorId,
            int? copyAccessFromEmployeeId)
        {
            // TODO: Проверка на состояние и т.д.

            RequesterId = requesterId;
            ObjectId = objectId;
            RequestTypeId = requestTypeId;
            ImportanceId = importanceId;
            Subject = subject;
            Description = description;
            IsWithoutSpecification = isWithoutSpecification;
            RequesterSupervisorId = requesterSupervisorId;
            CopyAccessFromEmployeeId = copyAccessFromEmployeeId;
        }

        public void SetGeneralDataFromRegister(
            int? requesterId,
            int? objectId,
            RequestTypeEnum? requestTypeId,
            ImportanceEnum? importanceId,
            string? subject,
            string? description,
            bool? isWithoutSpecification,
            int? copyAccessFromEmployeeId)
        {
            // TODO: Проверка на состояние и т.д.

            RequesterId = requesterId;
            ObjectId = objectId;
            RequestTypeId = requestTypeId;
            ImportanceId = importanceId;
            Subject = subject;
            Description = description;
            IsWithoutSpecification = isWithoutSpecification;
            CopyAccessFromEmployeeId = copyAccessFromEmployeeId;
        }

        public void SetGeneralDataFromKanban(
            string subject,
            string? solution,
            int? analystId,
            ComplexityEnum? complexityId,
            ImportanceEnum? importanceId,
            IEnumerable<string> tags)
        {
            // TODO: Проверка на состояние и т.д.

            if (StateId == RequestStateEnum.Completed)
            {
                return;
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(subject);

            Subject = subject;
            ExecutionCommentary = solution;
            AnalystId = analystId;
            ComplexityId = complexityId;
            ImportanceId = importanceId;
            Tags = tags;
        }

        public void SetServiceModule(RequestServiceEntity? service, RequestModule? module)
        {
            if (module?.Service?.Id != service?.Id)
            {
                throw new InvalidOperationException("Некорректная связка сервис-модуль");
            }

            Service = service;

            if (Service != null)
            {
                Module = module;
            }
        }

        // TODO: На самом деле здесь ещё будет добавление события таймера
        public void ManuallyAssignTo(EmployeeOrGroup executor)
        {
            // TODO: хз вообще будут ли они отличаться, пока что два метода оставил
            AutomaticallyAssignTo(executor);
        }

        internal void AutomaticallyAssignTo(EmployeeOrGroup executor, bool forced = false)
        {
            if (Executor == null || (!forced && executor == Executor))
            {
                return;
            }

            Executor = executor;

            if (executor.TypeId == EmployeeOrGroupTypeEnum.Group)
            {
                SetStateId(RequestStateEnum.Sent);
            }
            else
            {
                SetStateId(RequestStateEnum.Assigned);
            }

            AddDomainEvent(new RequestExecutorChangedDomainEvent(Id, Executor));
        }

        public void TakeToWork(int whoTakesId)
        {
            if (StateId is not (RequestStateEnum.Sent or RequestStateEnum.Assigned))
            {
                throw new InvalidOperationException("Некорректное состояние");
            }

            Executor = EmployeeOrGroup.FromEmployeeId(whoTakesId);
            HasBeenInWorkPreviously = true;
            // TODO: это вообще точно нужно?
            ExecutionCommentary = null;

            SetStateId(RequestStateEnum.InWork);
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

        internal void Complete(string solution, int whoCompletesId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(solution);

            ExecutionCommentary = solution;
            CompletedAt = DateTime.Now;

            if (Executor == null || Executor.TypeId == EmployeeOrGroupTypeEnum.Group)
            {
                Executor = EmployeeOrGroup.FromEmployeeId(whoCompletesId);
            }

            SetStateId(RequestStateEnum.Completed);
        }

        public void Reject(string rejectionCommentary, int whoRejectesId)
        {
            ExecutionCommentary = rejectionCommentary;
            CompletedAt = DateTime.Now;
            Executor = EmployeeOrGroup.FromEmployeeId(whoRejectesId);

            SetStateId(RequestStateEnum.Rejected);
        }

        internal void AddApproving(Approving approving)
        {
            CurrentApprovingId = approving.Id;
            SetStateId(RequestStateEnum.OnApproving);
        }

        internal void Close(RequestGrade grade)
        {
            Grade = grade;

            SetStateId(RequestStateEnum.Closed);

            if (IsKanbanRequest)
            {
                StageId = KanbanStageEnum.Completed;
            }
        }

        public WorkTask MakeNewTask()
        {
            var tasksNumber = _taskIds.Count + 1;

            var task = new WorkTask(this, tasksNumber);
            _taskIds.Add(task.Id);

            return task;
        }

        public void MoveToStage(KanbanStageEnum stage)
        {
            var validForMoving = IsKanbanRequest
                && !IsArchived
                && StateId is not (RequestStateEnum.Draft or RequestStateEnum.Closed or RequestStateEnum.Rejected)
                && GetKanbanStageChangeValidations(stage)
                    .All(s => s);

            if (!validForMoving)
            {
                throw new InvalidOperationException("Некорректные данные или неподдерживаемый переход");
            }

            StageId = stage;
        }

        private IEnumerable<bool> GetKanbanStageChangeValidations(KanbanStageEnum stage)
        {
            yield return stage is KanbanStageEnum.Idea or KanbanStageEnum.TicketList or KanbanStageEnum.TaskList;

            if (stage is KanbanStageEnum.TicketList or KanbanStageEnum.TaskList)
            {
                yield return AnalystId != null;
                yield return Subject != null;
                yield return ComplexityId.HasValue;
            }

            if (stage is KanbanStageEnum.TaskList)
            {
                yield return Tasks.Count > 0;
            }
        }

        // TODO: Всё очень прикольно, но, к сожалению, нам нужно будет при каждом изменении состояния писать историю + сохранять историю эвента
        // Так что всё это перекочует в отдельный сервис
        private void SetStateId(RequestStateEnum stateId)
        {
            var previousStateId = StateId;
            StateId = stateId;
            AddDomainEvent(new RequestStateChangedDomainEvent(previousStateId, StateId));
        }
    }
}
