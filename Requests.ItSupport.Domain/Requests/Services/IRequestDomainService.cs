using Requests.Shared.Common;

namespace Requests.ItSupport.Domain.Requests.Services
{
    public interface IRequestDomainService
    {
        Task CloseFromJournalAsync(Request request, RequestGrade grade, int whoClosingId, CancellationToken cancellationToken = default);
        Task CompleteFromRegisterAsync(Request request, int whoCompletesId, string solution, CancellationToken cancellationToken = default);
        Task StartWorkOnRequestAsync(Request request, CancellationToken cancellationToken = default);
        Task SendFromDraftAsync(Request request, int whoSendingId, CancellationToken cancellationToken = default);
    }
}