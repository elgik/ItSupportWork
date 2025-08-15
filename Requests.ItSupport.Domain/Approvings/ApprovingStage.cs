using Requests.Shared.FileStorage;

namespace Requests.ItSupport.Domain.Approvings
{
    public class ApprovingStage
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public Approving Approving { get; private set; }

        public EmployeeOrGroup Approver { get; internal set; }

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

        public int? AttachmentId { get; internal set; }

        public Attachment? Attachment { get; private set; }

        public int? WhoSignedId { get; private set; }

        public DateTime? WhenSigned { get; private set; }

        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; }

#nullable disable
        private ApprovingStage() { }
#nullable enable

        internal ApprovingStage(Approving approving, EmployeeOrGroup approver, string? name, bool needAttachment)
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

        internal void SetApprover(EmployeeOrGroup approver)
        {
            if (StateId is not ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove)
            {
                return;
            }

            Approver = approver;


        }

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
