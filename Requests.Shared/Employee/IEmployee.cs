using Requests.Shared.Core;

namespace Requests.Shared.Employee
{
    // TODO: Возможно, выделить доп. интерфейс для ассистентов/секретарей, т.к., например, в КЦ эти связи не используются
    public interface IEmployee : IEntity
    {
        /// <summary>
        /// Фамилия
        /// </summary>
        public string? Surname { get; }

        /// <summary>
        /// Имя
        /// </summary>
        public string? Name { get; }

        /// <summary>
        /// Отчество
        /// </summary>
        public string? FatherName { get; }

        /// <summary>
        /// Фамилия И.О.
        /// </summary>
        public string? Initials { get; }

        public bool IsArchived { get; }

        /// <summary>
        /// Работает ли сейчас в КРОСТЕ (или уволен)
        /// </summary>
        public bool IsCurrentlyWorking { get; }

        public string? Email { get; }

        public string? Password { get; }

        /// <summary>
        /// Что-то вроде департамента, в котором работает сотрудник
        /// </summary>
        public string? OrganizationCode { get; }

        public string? Position { get; }

        // TODO: Технически эту таблицу можно нормализовать, но надо ли это делать?
        public int? LevelOneId { get; }
        public string? LevelOneName { get; }

        public int? LevelTwoId { get; }
        public string? LevelTwoName { get; }

        public int? LevelThreeId { get; }
        public string? LevelThreeName { get; }

        public int? LevelFourId { get; }
        public string? LevelFourName { get; }

        /// <summary>
        /// Начальники, если текущий пользователь является секретарём
        /// </summary>
        public IEnumerable<IEmployee> GetSupervisors();

        /// <summary>
        /// Секретари, если текущий пользователь является начальником
        /// </summary>
        public IEnumerable<IEmployee> GetAssistants();

        //protected Employee() { }
    }
}
