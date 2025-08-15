namespace Requests.Shared.Employee.Settings
{
    public class EmployeeSettingsService(
        IEmployeeSettingsRepository settingsRepository,
        ICurrentUserRepository currentUserRepository) : IEmployeeSettingsService
    {
        private int CurrentUserId => currentUserRepository.GetId();

        public async Task CreateOrUpdateManyAsync(IReadOnlyCollection<SaveEmployeeSettingsDto> dtos)
        {
            if (dtos.Count == 0)
            {
                return;
            }

            var settings = await settingsRepository.GetAllByEmployeeIdAsync(currentUserRepository.GetId());

            var settingsForUpdate = settings.Join(
                dtos,
                entity => new { entity.Scope, entity.Key },
                dto => new { dto.Scope, dto.Key },
                (entity, dto) => (entity, dto));
            foreach (var (entity, dto) in settingsForUpdate)
            {
                entity.JsonValue = dto.Value.GetRawText();
            }

            var newSettings = dtos
                .Where(s => !settings.Any(x => x.Scope == s.Scope && x.Key == s.Key))
                .Select(s => new EmployeeSettings(CurrentUserId, s.Scope, s.Key, s.Value.GetRawText()));

            await settingsRepository.CreateManyAsync(newSettings);
        }

        public async Task<IEnumerable<GetEmployeeSettingsDto>> GetCurrentEmployeeSettingsForClientAsync()
            => await settingsRepository.GetByEmployeeIdForClientAsync(currentUserRepository.GetId());
    }
}
