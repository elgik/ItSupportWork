using System.ComponentModel.DataAnnotations;

namespace Requests.Shared.Common
{
    public enum PriorityEnum
    {
        /// <summary>
        /// Низкий
        /// </summary>
        [Display(Name = "Низкий")]
        Low = 0,
        /// <summary>
        /// Средний
        /// </summary>
        [Display(Name = "Средний")]
        Medium = 1,
        /// <summary>
        /// Высокий
        /// </summary>
        [Display(Name = "Высокий")]
        High = 2,
        /// <summary>
        /// Критичный
        /// </summary>
        [Display(Name = "Критичный")]
        Critical = 3,
    }
}
