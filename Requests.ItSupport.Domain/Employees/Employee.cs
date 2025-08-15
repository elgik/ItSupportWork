using Requests.Shared.Employee;

namespace Requests.ItSupport.Domain.Employees
{
    public class Employee : IEmployee
    {
        public string? Surname { get; private set; }
        public string? Name { get; private set; }
        public string? FatherName { get; private set; }
        public string? Initials { get; private set; }
        public bool IsArchived { get; private set; }
        public bool IsCurrentlyWorking { get; private set; }
        public string? Email { get; private set; }
        public string? Password { get; private set; }
        public string? OrganizationCode { get; private set; }
        public string? Position { get; private set; }
        public int? LevelOneId { get; private set; }
        public string? LevelOneName { get; private set; }
        public int? LevelTwoId { get; private set; }
        public string? LevelTwoName { get; private set; }
        public int? LevelThreeId { get; private set; }
        public string? LevelThreeName { get; private set; }
        public int? LevelFourId { get; private set; }
        public string? LevelFourName { get; private set; }
        public int Id { get; private set; }

        public IEnumerable<Employee> Assistants { get; private set; } = new List<Employee>();
        public IEnumerable<IEmployee> GetAssistants() => Assistants;

        public IEnumerable<Employee> Supervisors { get; private set; } = new List<Employee>();
        public IEnumerable<IEmployee> GetSupervisors() => Supervisors;

        public int? ExecutionGroupId { get; private set; }

        public ExecutionGroup? ExecutionGroup { get; private set; }
    }
}
