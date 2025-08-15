using Requests.ItSupport.Domain.Employees;

namespace Requests.ItSupport.Domain.Approvings
{
    public class ApprovingDomainService(IEmployeeRepository employeeRepository) : IApprovingDomainService
    {
        public async Task ApproveCurrentStageAsync(Approving approving, int whoApprovesId, string password)
        {
            if (approving.StateId != ApprovingStateEnum.InProcess)
            {
                throw new InvalidOperationException("Некорректное состояние");
            }

            ArgumentNullException.ThrowIfNull(approving.CurrentStage);
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            await ThrowIfCantApproveAsync(approving.CurrentStage.Approver, whoApprovesId, password);

            approving.ApproveCurrentStage(whoApprovesId);
        }

        public async Task DisaproveCurrentStageAsync(Approving approving, int whoDisaprovesId, string password)
        {
            if (approving.StateId != ApprovingStateEnum.InProcess)
            {
                throw new InvalidOperationException("Некорректное состояние");
            }

            ArgumentNullException.ThrowIfNull(approving.CurrentStage);
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            await ThrowIfCantApproveAsync(approving.CurrentStage.Approver, whoDisaprovesId, password);

            approving.RejectCurrentStage(whoDisaprovesId);
        }

        private async Task ThrowIfCantApproveAsync(EmployeeOrGroup approver, int whoId, string password)
        {
            var canApprove = approver.TypeId switch
            {
                EmployeeOrGroupTypeEnum.Employee => await ValidateEmployeeApproverAsync(approver, whoId, password),
                EmployeeOrGroupTypeEnum.Group => await ValidateGroupApproverAsync(approver, whoId, password),
                _ => false,
            };

            if (!canApprove)
            {
                throw new InvalidOperationException("Недостаточно прав для согласования");
            }
        }

        private async Task<bool> ValidateEmployeeApproverAsync(EmployeeOrGroup stageApprover, int whoApprovesId, string password)
        {
            if (!stageApprover.EmployeeId.HasValue)
            {
                return false;
            }

            var approverEmployee = await employeeRepository.GetOrThrowAsync(stageApprover.EmployeeId.Value);

            var hasRights = approverEmployee.Id == whoApprovesId
                || approverEmployee.Supervisors.Any(s => s.Id == whoApprovesId);

            var validPassword = password == approverEmployee.Password;

            return hasRights && validPassword;
        }

        private async Task<bool> ValidateGroupApproverAsync(EmployeeOrGroup stageApprover, int whoApprovesId, string password)
        {
            if (!stageApprover.GroupId.HasValue)
            {
                return false;
            }

            var whoApproves = await employeeRepository.GetOrThrowAsync(whoApprovesId);

            var passwordOwner = new List<Employee>([whoApproves, .. whoApproves.Supervisors])
                .FirstOrDefault(s => s.Password == password);

            if (passwordOwner == null)
            {
                return false;
            }

            return passwordOwner.ExecutionGroupId == stageApprover.GroupId;
        }
    }
}
