namespace Requests.Shared.UserGridSettings
{
    public interface IUserGridSettingsRepository
    {
        Task<UserGridSettings?> GetAsync(int employeeId, string gridName);

        Task CreateAsync(UserGridSettings settings);
    }
}
