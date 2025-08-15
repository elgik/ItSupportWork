using Requests.ItSupport.Domain.Employees;
using Requests.Shared.Core;
using System.Linq.Expressions;

namespace Requests.ItSupport.Domain
{
    public enum EmployeeOrGroupTypeEnum
    {
        Employee,
        Group,
    }

    public class EmployeeOrGroup : ValueObject
    {
        public EmployeeOrGroupTypeEnum TypeId { get; private set; }

        public Employee? Employee { get; private set; }

        public int? EmployeeId { get; private set; }

        public ExecutionGroup? Group { get; private set; }

        public int? GroupId { get; private set; }

        private EmployeeOrGroup() { }

        public static EmployeeOrGroup FromEmployeeId(int employeeId)
        {
            return new EmployeeOrGroup
            {
                TypeId = EmployeeOrGroupTypeEnum.Employee,
                EmployeeId = employeeId
            };
        }

        public static EmployeeOrGroup FromGroupId(int groupId)
        {
            return new EmployeeOrGroup
            {
                TypeId = EmployeeOrGroupTypeEnum.Employee,
                GroupId = groupId,
            };
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return TypeId;
            yield return EmployeeId;
            yield return GroupId;
        }
    }
}
