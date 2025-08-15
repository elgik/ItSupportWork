using Requests.ItSupport.Domain.Requests;

namespace Requests.ItSupport.Application.History
{
    public interface IRequestHistoryApplicationService
    {
        Task CreateVersionAsync(Request request, string operationName);
        Task CreateVersionIfDifferenentAsync(Request request, string operationName);
    }
}