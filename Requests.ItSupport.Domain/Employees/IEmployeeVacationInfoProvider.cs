namespace Requests.ItSupport.Domain.Employees
{
    public interface IEmployeeVacationInfoProvider
    {
        Task<bool> IsInVacationAsync(int employeeId);
    }
}
