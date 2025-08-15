namespace Requests.Shared.Employee.Settings
{
    public interface IEmployeeSettingsService
    {
        Task CreateOrUpdateManyAsync(IReadOnlyCollection<SaveEmployeeSettingsDto> dtos);
        Task<IEnumerable<GetEmployeeSettingsDto>> GetCurrentEmployeeSettingsForClientAsync();
    }
}