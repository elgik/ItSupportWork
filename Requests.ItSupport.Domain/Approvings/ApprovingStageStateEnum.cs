namespace Requests.ItSupport.Domain.Approvings
{
    public enum ApprovingStageStateEnum
    {
        WaitingForApprove = 1,
        Approved = 2,
        Rejected = 3,
        QueueForApprove = 4,
        NotRequiredForApprove = 5,
        NeedAttachment = 6,
    }
}
