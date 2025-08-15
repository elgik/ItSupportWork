namespace Requests.ItSupport.Domain.Employees
{
    public interface IExecutionGroupRespository
    {
        public Task<ExecutionGroup> GetOrThrowAsync(int id);
    }
}
