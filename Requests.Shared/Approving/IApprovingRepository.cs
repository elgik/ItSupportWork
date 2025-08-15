namespace Requests.Shared.Approving
{
    public interface IApprovingRepository 
    {
        Task CreateAsync(AbstractApproving approving);
    }
}
