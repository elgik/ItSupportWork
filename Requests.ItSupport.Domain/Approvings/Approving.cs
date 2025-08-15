using Org.BouncyCastle.Bcpg.Sig;
using Requests.Shared.Audit;
using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Approvings
{
    public class Approving : AggregateRoot, IHasCreateAudit, IHasUpdateAudit
    {
        public ApprovingStateEnum StateId { get; protected set; }

        public int EntityId { get; internal set; }

        protected readonly List<ApprovingStage> _stages = new();
        public IReadOnlyCollection<ApprovingStage> Stages => _stages.AsReadOnly();

        public ApprovingStage? CurrentStage
            => _stages.FirstOrDefault(s => s.StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.NeedAttachment);

        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }

        protected Approving()
        {
        }

        internal static Approving Create(IEnumerable<SaveApprovingStageCommand> stageDtos)
        {
            var approving = new Approving();

            foreach(var stageDto in stageDtos)
            {
                approving.MakeNewStage(stageDto.Approver, stageDto.Name, stageDto.NeedAttachment);
            }

            return approving;
        }

        internal ApprovingStage MakeNewStage(EmployeeOrGroup approver, string? name, bool needAttachment)
        {
            var stage = new ApprovingStage(this, approver, name, needAttachment);

            _stages.Add(stage);

            RecalcState();

            return stage;
        }

        internal void RemoveStages(Func<ApprovingStage, bool> predicate)
        {
            var currentStageId = CurrentStage?.Id;

            _stages
                .Where(s => s.StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove)
                .Where(predicate)
                .ToList()
                .ForEach(deletedStage => _stages.Remove(deletedStage));

            RecalcState();

            if (CurrentStage != null && currentStageId != CurrentStage.Id)
            {
                AddDomainEvent(new ApprovingCurrentStageChangedDomainEvent(Id, CurrentStage.Id));
            }
        }

        internal void ApproveCurrentStage(int whoId)
        {
            if (CurrentStage == null)
            {
                return;
            }

            var currentStageId = CurrentStage.Id;

            CurrentStage.Approve(whoId);

            RecalcState();

            if (currentStageId != CurrentStage.Id)
            {
                AddDomainEvent(new ApprovingCurrentStageChangedDomainEvent(Id, CurrentStage.Id));
            }
        }

        internal void RejectCurrentStage(int whoId)
        {
            if (CurrentStage == null)
            {
                return;
            }

            CurrentStage.Reject(whoId);

            RecalcState();
        }

        internal void ChangeStageAttachmentId(int stageId, int? attachmentId)
        {
            var stage = _stages.FirstOrDefault(s => s.Id == stageId);

            if (stage == null 
                || stage.StateId is not (ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.NeedAttachment)
                || stage.AttachmentId == attachmentId)
            {
                return;
            }

            if (stage.StateId == ApprovingStageStateEnum.NeedAttachment
                && !stage.AttachmentId.HasValue
                && attachmentId.HasValue)
            {
                stage.StateId = ApprovingStageStateEnum.Approved;
            }

            stage.AttachmentId = attachmentId;

            RecalcState();
        }

        internal void ChangeStageApproverId(int stageId, EmployeeOrGroup approver)
        {
            var stage = _stages.FirstOrDefault(s => s.Id == stageId);

            if (stage == null
                || stage.StateId is not (ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove))
            {
                return;
            }

            stage.Approver = approver;
        }

        internal void RecalcState()
        {
            StateId = GetNewStateId();

            for (int i = 0; i < _stages.Count; i++)
            {
                _stages[i].Order = i + 1;
            }

            if (StateId == ApprovingStateEnum.Rejected)
            {
                foreach (var stage in _stages.Where(s => s.StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove))
                {
                    stage.StateId = ApprovingStageStateEnum.NotRequiredForApprove;
                }
            }

            if (StateId == ApprovingStateEnum.InProcess)
            {
                var currentStage = _stages
                    .OrderBy(s => s.Order)
                    .FirstOrDefault(s => s.StateId != ApprovingStageStateEnum.Approved);
                if (currentStage != null)
                {
                    if (currentStage.StateId == ApprovingStageStateEnum.QueueForApprove)
                    {
                        currentStage.StateId = ApprovingStageStateEnum.WaitingForApprove;
                    }

                    foreach (var stage in _stages.Where(s => s.Order > currentStage.Order))
                    {
                        stage.StateId = ApprovingStageStateEnum.QueueForApprove;
                    }
                }
            }
        }

        private ApprovingStateEnum GetNewStateId()
        {
            // Если все этапы согласованы или этапов нет, то результат согласования "согласовано"
            if (_stages.All(s => s.StateId == ApprovingStageStateEnum.Approved))
            {
                return ApprovingStateEnum.Completed;
            }

            // Если есть хотя бы один отклонённый этап, то результат согласования - "отклонено"
            if (_stages.Any(s => s.StateId == ApprovingStageStateEnum.Rejected))
            {
                return ApprovingStateEnum.Rejected;
            }

            return ApprovingStateEnum.InProcess;
        }
    }
}
