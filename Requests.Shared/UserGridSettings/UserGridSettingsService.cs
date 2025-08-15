namespace Requests.Shared.UserGridSettings
{
    public class UserGridSettingsService<TRepository>(
        TRepository repository,
        ICurrentUserRepository currentUserRepository) : IUserGridSettingsService<TRepository>
        where TRepository : IUserGridSettingsRepository
    {
        private int CurrentUserId => currentUserRepository.GetId();

        public async Task<GetUserGridSettingsDto?> GetDtoAsync(string gridName)
        {
            var gridSettings = await repository.GetAsync(CurrentUserId, gridName);

            return gridSettings != null
                ? new()
                {
                    State = gridSettings.SerializedDevExtremeState,
                    IsAutoRefreshOn = gridSettings.IsAutoRefreshOn,
                }
                : null;
        }

        public async Task UpdateStateAsync(SaveUserGridSettingsDto dto)
        {
            var gridSettings = await GetOrCreateAsync(CurrentUserId, dto.GridName);

            gridSettings.SerializedDevExtremeState = dto.SerializedState;
        }

        public async Task UpdateAutoRefreshAsync(SaveUserGridSettingsDto dto)
        {
            var gridSettings = await GetOrCreateAsync(CurrentUserId, dto.GridName);

            gridSettings.IsAutoRefreshOn = dto.IsAutoRefreshOn ?? false;
        }

        private async Task<UserGridSettings> GetOrCreateAsync(int employeeId, string name)
        {
            var gridSettings = await repository.GetAsync(employeeId, name);
            if (gridSettings == null)
            {
                gridSettings = new(employeeId, name);
                await repository.CreateAsync(gridSettings);
            }

            return gridSettings;
        }
    }
}
