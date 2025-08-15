using Requests.ItSupport.Domain.Approvings;

namespace Requests.ItSupport.Domain.Requests.Services
{
    public interface IRequestApprovingDomainService
    {
        Task ApproveCurrentStageOfRequestApprovingAsync(Request request, int whoApprovesId, string password);
        Task DisaproveCurrentStageOfRequestApprovingAsync(Request request, int whoDisaprovesId, string password, string rejectionCommentary);
        Task UpdateRequestApprovingFromJournalAsync(Request request, IEnumerable<SaveApprovingStageCommand> stages);
        Task UpdateRequestApprovingFromRegisterAsync(Request request, IEnumerable<SaveApprovingStageCommand> stages);
    }
}