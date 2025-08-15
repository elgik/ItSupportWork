namespace Requests.Shared.Employee.Settings
{
    public interface IEmployeeSettingsRepository
    {
        Task<EmployeeSettings?> GetAsync(int employeeId, string scope, string key);

        Task<IEnumerable<EmployeeSettings>> GetAllByEmployeeIdAsync(int employeeId);

        Task CreateAsync(EmployeeSettings employeeSettings);

        Task CreateManyAsync(IEnumerable<EmployeeSettings> employeeSettings);

        Task<IEnumerable<GetEmployeeSettingsDto>> GetByEmployeeIdForClientAsync(int employeeId);
    }
}
