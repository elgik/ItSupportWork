using Requests.Shared.Audit;
using Requests.Shared.Employee;
using Requests.Shared.FileStorage;

namespace Requests.Shared.Approving
{
    public class ApprovingStage : IHasCreateAudit
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public AbstractApproving Approving { get; private set; }

        public IEmployee Approver 
        {
            get;
            internal set;
        }

        public ApprovingStageStateEnum StateId { get; internal set; } = ApprovingStageStateEnum.WaitingForApprove;

        public int Order { get; internal set; }

        private bool _needAttachment;
        public bool NeedAttachment
        {
            get => _needAttachment;
            internal set
            {
                if (StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove)
                {
                    _needAttachment = value;
                }
            }
        }

        private Attachment? _attachment;
        public Attachment? Attachment
        {
            get => _attachment;
            set
            {
                if (StateId is not (ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.NeedAttachment)
                    || Attachment?.Id == value?.Id)
                {
                    return;
                }

                if (StateId == ApprovingStageStateEnum.NeedAttachment && _attachment == null && value != null)
                {
                    StateId = ApprovingStageStateEnum.Approved;
                }

                _attachment = value;

                Approving.RecalcState();
            }
        }

        public int? WhoSignedId { get; private set; }

        public DateTime? WhenSigned { get; private set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

#nullable disable
        private ApprovingStage() { }
#nullable enable

        internal ApprovingStage(AbstractApproving approving, IEmployee approver, string? name, bool needAttachment)
        {
            Approving = approving;
            Approver = approver;
            Name = name ?? "Согласующий";
            NeedAttachment = needAttachment;
        }

        internal void Approve(int whoId) 
            => ChangeState(whoId, ApprovingStageStateEnum.Approved);

        internal void Reject(int whoId) 
            => ChangeState(whoId, ApprovingStageStateEnum.Rejected);

        private void ChangeState(int whoId, ApprovingStageStateEnum nextState)
        {
            if (StateId != ApprovingStageStateEnum.WaitingForApprove)
            {
                throw new InvalidOperationException("Некорректное состояние этапа");
            }

            StateId = nextState == ApprovingStageStateEnum.Approved && NeedAttachment && Attachment == null
                ? ApprovingStageStateEnum.NeedAttachment
                : nextState;            

            WhoSignedId = whoId;
            WhenSigned = DateTime.Now;

            Approving.RecalcState();
        }
    }
}
