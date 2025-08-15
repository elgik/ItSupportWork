
namespace Requests.ItSupport.Domain.Approvings
{
    public interface IApprovingDomainService
    {
        Task ApproveCurrentStageAsync(Approving approving, int whoApprovesId, string password);
        Task DisaproveCurrentStageAsync(Approving approving, int whoDisaprovesId, string password);
    }
}