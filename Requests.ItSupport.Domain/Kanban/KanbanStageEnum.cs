namespace Requests.ItSupport.Domain.Kanban
{
    public enum KanbanStageEnum
    {
        /// <summary>
        /// Идея
        /// </summary>
        Idea = 10,

        /// <summary>
        /// Список заявок
        /// </summary>
        TicketList = 20,

        /// <summary>
        /// Список задач
        /// </summary>
        TaskList = 30,

        /// <summary>
        /// Анализ задач
        /// </summary>
        TaskAnalysis = 50,

        /// <summary>
        /// Разработка
        /// </summary>
        Development = 60,

        /// <summary>
        /// Тестирование бизнес-аналитиком
        /// </summary>
        AnalystTesting = 70,

        /// <summary>
        /// Тестирование заявителем
        /// </summary>
        RequesterTesting = 80,

        /// <summary>
        /// Завершено
        /// </summary>
        Completed = 90
    }
}
