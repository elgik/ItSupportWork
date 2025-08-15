namespace Requests.ItSupport.Domain.Requests.Enum
{
    public enum RequestStateEnum
    {
        Draft = 24881,
        /// <summary>
        /// Заявка на согласовании
        /// </summary>
        OnApproving = 186867,
        /// <summary>
        /// Заявка отправлена
        /// </summary>
        Sent = 24884,
        /// <summary>
        /// Заявка в работе
        /// </summary>
        InWork = 25175,
        /// <summary>
        /// Заявка назначена на сотрудника
        /// </summary>
        Assigned = 130489,
        /// <summary>
        /// Заявка выполнена, в десктопе "Проведён"
        /// </summary>
        Completed = 24882,
        /// <summary>
        /// Заявка закрыта
        /// </summary>
        Closed = 29612,
        /// <summary>
        /// Заявка отклонена, в десктопе "Отклонён"
        /// </summary>
        Rejected = 26919,
    }
}
