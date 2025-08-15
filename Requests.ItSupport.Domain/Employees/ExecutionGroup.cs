using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Employees
{
    public class ExecutionGroup : IEntity
    {
        public const int IT_SUPPORT_EXECUTORS_GROUP_ID = 8;

        public const int ONE_S_USO_SUPPORT_GROUP_ID = 9;

        public int Id { get; private set; }

        public string Name { get; internal set; }

        public Employee? Supervisor { get; internal set; }

        private List<Employee> _employees = new();
        public IReadOnlyCollection<Employee> Employees => _employees.AsReadOnly();

        //private readonly List<ExecutorGroupWorkDaySchedule> _workDays = new();
        //public IReadOnlyList<ExecutorGroupWorkDaySchedule> WorkDays => _workDays.AsReadOnly();

#nullable disable
        private ExecutionGroup() { }
#nullable enable
    }
}
