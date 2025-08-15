namespace Requests.Shared.Employee
{
    public interface IEmployeeRepository<TEmployee>
        where TEmployee : IEmployee
    {
        public Task<TEmployee?> GetAsync(int id);
        Task<TEmployee?> GetWithRelatedEmployeesAsync(int id);
        public Task<IEnumerable<TEmployee>> GetManyAsync(IEnumerable<int> ids);
    }
}
