namespace Requests.ItSupport.Domain.Employees
{
    public interface IEmployeeRepository
    {
        public Task<Employee> GetOrThrowAsync(int id);

        public Task<Employee?> GetByOptionAsync(string option, int programId);
    }
}
