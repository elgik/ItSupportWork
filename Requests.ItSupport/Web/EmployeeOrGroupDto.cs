using Requests.ItSupport.Domain;

namespace Requests.ItSupport.Application.Web
{
    public class EmployeeOrGroupDto
    {
        public EmployeeOrGroupTypeEnum TypeId { get; set; }

        public int? Id { get; set; }

        public EmployeeOrGroupDto() { }

        public EmployeeOrGroupDto(EmployeeOrGroupTypeEnum typeId, int? id)
        {
            TypeId = typeId;
            Id = id;
        }

        public EmployeeOrGroupDto(EmployeeOrGroup employeeOrGroup)
        {
            TypeId = employeeOrGroup.TypeId;
            Id = employeeOrGroup.TypeId == EmployeeOrGroupTypeEnum.Employee ? employeeOrGroup.EmployeeId : employeeOrGroup.GroupId;
        }
    }
}
