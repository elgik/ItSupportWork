using Requests.Shared.Audit;
using Requests.Shared.Core;
using Requests.Shared.Employee;

namespace Requests.Shared.Approving
{
    public abstract class AbstractApproving : IEntity, IHasCreateAudit, IHasUpdateAudit
    {
        public int Id { get; protected set; }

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

        protected AbstractApproving()
        {
        }

        internal ApprovingStage MakeNewStage(IEmployee approver, string? name, bool needAttachment)
        {
            var stage = new ApprovingStage(this, approver, name, needAttachment);
            _stages.Add(stage);

            RecalcState();

            return stage;
        }

        internal void RemoveStages(Func<ApprovingStage, bool> predicate)
        {
            _stages
                .Where(s => s.StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove)
                .Where(predicate)
                .ToList()
                .ForEach(deletedStage => _stages.Remove(deletedStage));

            RecalcState();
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
                foreach(var stage in _stages.Where(s => s.StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove))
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

                    foreach(var stage in _stages.Where(s => s.Order > currentStage.Order))
                    {
                        stage.StateId = ApprovingStageStateEnum.QueueForApprove;
                    }
                }
            }
        }

        public ApprovingStateEnum GetNewStateId()
        {
            // Если все этапы согласованы или этапов нет, то результат согласования "согласовано"
            if (_stages.All(s => s.StateId == ApprovingStageStateEnum.Approved))
            {
                return ApprovingStateEnum.Approved;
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
