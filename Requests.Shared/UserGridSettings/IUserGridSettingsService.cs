namespace Requests.Shared.UserGridSettings
{
    public interface IUserGridSettingsService<TRepository>
        where TRepository : IUserGridSettingsRepository
    {
        Task<GetUserGridSettingsDto?> GetDtoAsync(string gridName);
        Task UpdateAutoRefreshAsync(SaveUserGridSettingsDto dto);
        Task UpdateStateAsync(SaveUserGridSettingsDto dto);
    }
}