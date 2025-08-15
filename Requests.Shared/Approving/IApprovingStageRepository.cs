namespace Requests.Shared.Approving
{
    public interface IApprovingStageRepository
    {
        public Task CreateManyAsync(IEnumerable<ApprovingStage> stages);
    }
}
