namespace Requests.ItSupport.Domain.Approvings
{
    public interface IApprovingStageRepository
    {
        public Task CreateAsync(ApprovingStage approvingStage);
    }
}
