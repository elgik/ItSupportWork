using Requests.ItSupport.Domain.Approvings;

namespace Requests.ItSupport.Domain.Requests.Services
{
    public interface IRequestApprovalStageCalculator
    {
        Task<IEnumerable<SaveApprovingStageCommand>> CalculateAsync(Request request);
    }
}