using System.ComponentModel.DataAnnotations;

namespace Requests.Shared.Common
{
    public enum CommonStateIdsEnum
    {
        /// <summary>
        /// Черновик
        /// </summary>
        [Display(Name = "Черновик")]
        Draft = 24881,

        /// <summary>
        /// На согласовании
        /// </summary>
        [Display(Name = "На согласовании")]
        OnApproving = 186867,

        /// <summary>
        /// Отправлена
        /// </summary>
        [Display(Name = "Отправлена")]
        Sent = 24884,

        /// <summary>
        /// В работе
        /// </summary>
        [Display(Name = "В работе")]
        InWork = 25175,

        /// <summary>
        /// Назначена
        /// </summary>
        [Display(Name = "Назначана")]
        Assigned = 130489,

        /// <summary>
        /// Выполнена
        /// </summary>
        [Display(Name = "Выполнена")]
        Completed = 24882,

        /// <summary>
        /// Закрыта
        /// </summary>
        [Display(Name = "Закрыта")]
        Closed = 29612,

        /// <summary>
        /// Отклонена
        /// </summary>
        [Display(Name = "Отклонена")]
        Rejected = 26919,

        /// <summary>
        /// Приостановлена
        /// </summary>
        [Display(Name = "Приостановлена")]
        Paused = 226570,

        /// <summary>
        /// Ожидает ответа
        /// </summary>
        [Display(Name = "Ожидает ответа")]
        ResponsePending = 226571,
    }
}
