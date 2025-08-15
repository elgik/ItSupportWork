using Requests.ItSupport.Application.Approvings;
using Requests.ItSupport.Application.Kanban;
using Requests.ItSupport.Application.Web.Write.Dtos;
using Requests.ItSupport.Domain.Kanban;

namespace Requests.ItSupport.Application
{
    public interface IRequestApplicationCommandService
    {
        Task ApproveAsync(ChangeApprovingStageStateDto dto);
        Task CloseAsync(CloseRequestDto dto);
        Task CompleteAsync(CompleteRequestDto dto);
        Task DisapproveAsync(ChangeApprovingStageStateDto dto);
        Task EditAsync(int id);
        Task MoveToArchiveAsync(int id);
        Task MoveToStageAsync(int id, KanbanStageEnum stage, CancellationToken cancellationToken = default);
        Task RejectAsync(RejectRequestDto dto);
        Task ReturnAsync(ReturnRequestDto dto);
        Task SaveFromJournalAsync(SaveFromJournalRequestDto dto);
        Task SaveFromKanbanAsync(UpdateRequestFromKanbanDto dto, CancellationToken cancellationToken = default);
        Task SaveFromRegisterAsync(SaveFromRegisterRequestDto dto);
        Task SendFromJournalAsync(SendRequestDto dto);
        Task TakeToWorkAsync(int id);
        Task<int> TransformToTaskAsync(int id, CancellationToken cancellationToken = default);
    }
}