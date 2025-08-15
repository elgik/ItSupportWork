namespace Requests.Shared.History
{
    public class HistoryTableRowDto(
        int createdBy,
        DateTime createdAt,
        string title,
        string? actionType = null,
        string? titleExtraItemsType = null,
        IEnumerable<string>? titleExtraItems = null,
        IEnumerable<HistoryChangesSubTableRowDto>? changesRows = null)
    {
        public int CreatedById { get; set; } = createdBy;

        public DateTime CreatedAt { get; set; } = createdAt;

        public string? Title { get; set; } = title;

        public string? ActionType { get; set; } = actionType;

        public string? TitleExtraItemsType { get; set; } = titleExtraItemsType;

        public IEnumerable<string> TitleExtraItems { get; set; } = titleExtraItems ?? [];

        public IEnumerable<HistoryChangesSubTableRowDto> ChangesRows { get; set; } = changesRows ?? [];

        public HistoryTableRowDto(
            EntityHistoryVersion version,
            string title,
            string? actionType = null,
            string? titleExtraItemsType = null,
            IEnumerable<string>? titleExtraItems = null,
            IEnumerable<HistoryChangesSubTableRowDto>? changesRows = null)
            : this(version.CreatedBy, version.CreatedAt, title, actionType, titleExtraItemsType, titleExtraItems, changesRows)
        {
        }
    }

    public class HistoryChangesSubTableRowDto(string propertyName, string propertyTranslation, string? previousValue = null, string? currentValue = null)
    {
        public string PropertyName { get; set; } = propertyName;
        public string PropertyTranslation { get; set; } = propertyTranslation;
        public string? PreviousValue { get; set; } = previousValue;
        public string? CurrentValue { get; set; } = currentValue;
    }
}
