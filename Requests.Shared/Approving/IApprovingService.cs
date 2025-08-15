using Requests.Shared.Core;
using Requests.Shared.Employee;
using Requests.Shared.FileStorage;

namespace Requests.Shared.Approving
{
    public interface IApprovingService<TEmployee, TAttachmentRepository>
        where TEmployee : IEmployee
        where TAttachmentRepository : IAttachmentRepository
    {
        Task ApproveCurrentStageAsync(AbstractApproving approving, int whoId, string stageApproverPassword);
        Task<T> CreateAsync<T>(IEntity entity, IEnumerable<SaveApprovingStageCommand> stagesDtos) where T : AbstractApproving, new();
        Task RejectCurrentStageAsync(AbstractApproving approving, int whoId, string stageApproverPassword);
        Task UpdateStagesApproversAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stagesDtos);
        Task UpdateStagesAttachmentsAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stagesDtos);
        Task UpdateStagesStructureAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stagesDtos);
    }
}