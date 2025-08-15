using Requests.ItSupport.Domain.Kanban;
using Requests.Shared.Common;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Kanban
{
    public class UpdateRequestFromKanbanDto
    {
        /// <summary>
        /// Id заявки
        /// </summary>
        public required int Id { get; set; }

        /// <summary>
        /// Id аналитика
        /// </summary>
        public int? AnalystId { get; set; }

        /// <summary>
        /// Тема
        /// </summary>
        public string? Subject { get; set; }

        /// <summary>
        /// Сложность
        /// </summary>
        public ComplexityEnum? ComplexityId { get; set; }

        /// <summary>
        /// Важность
        /// </summary>
        public ImportanceEnum? ImportanceId { get; set; }

        /// <summary>
        /// Решение
        /// </summary>
        public string? Solution { get; set; }

        /// <summary>
        /// Список меток (тэгов)
        /// </summary>
        public IEnumerable<string> Tags { get; set; } = [];

        /// <summary>
        /// Файлы заявки
        /// </summary>
        public IEnumerable<AttachmentChangeDto> Attachments { get; set; } = [];
    }
}
