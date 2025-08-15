namespace Requests.ItSupport.Domain.Kanban
{
    public enum KanbanStateEnum
    {
        /// <summary>
        /// Зарегистрирована
        /// </summary>
        Registered = 10,

        /// <summary>
        /// Ожидает
        /// </summary>
        WaitingForDecomposition = 20,

        /// <summary>
        /// Декомпозирована на задачи
        /// </summary>
        Decomposed = 30,

        /// <summary>
        /// В работе
        /// </summary>
        WorkInProgress = 40,

        /// <summary>
        /// Передана в тестирование пользователю
        /// </summary>
        RequesterTesting = 50,

        /// <summary>
        /// Завершена
        /// </summary>
        Completed = 60,

        /// <summary>
        /// Отклонена
        /// </summary>
        Rejected = 70,
    }
}
