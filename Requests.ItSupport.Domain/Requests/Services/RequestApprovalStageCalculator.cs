using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.Employees;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.Shared;

namespace Requests.ItSupport.Domain.Requests.Services
{
    public class RequestApprovalStageCalculator(IEmployeeRepository employeeRepository) : IRequestApprovalStageCalculator
    {
        // TODO: Добавить групповой этап ОТП ИС
        public async Task<IEnumerable<SaveApprovingStageCommand>> CalculateAsync(Request request) => request switch
        {
            {
                RequestTypeId: not RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ERP,
                Module.Id: RequestModuleKnownIds.ERP_HR
            } =>
            [
                GetRequesterSupervisorStage(request),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ERP_HR_ANALYST),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ERP_SUPERVISOR),
            ],

            {
                RequestTypeId: not RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ERP,
                Module.Id: RequestModuleKnownIds.MKZ
            } =>
            [
                GetRequesterSupervisorStage(request),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.MKZ_ANALYST),
            ],

            {
                RequestTypeId: not RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ERP
            } =>
            [
                GetRequesterSupervisorStage(request),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ERP_SUPERVISOR),
            ],

            {
                RequestTypeId: not RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ONE_S,
                Module.Id: RequestModuleKnownIds.ONE_S_HR or RequestModuleKnownIds.OTIZ
            } =>
            [
                GetRequesterSupervisorStage(request),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ONE_S_OTIZ_AND_HR_ANALYST),
            ],

            {
                RequestTypeId: not RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ONE_S
            } =>
            [
                GetRequesterSupervisorStage(request),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ONE_S_SUPERVISOR),
            ],

            {
                RequestTypeId: RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ERP
            } =>
            [
                GetRequesterSupervisorStage(request, false),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ERP_SUPERVISOR),
            ],

            {
                RequestTypeId: RequestTypeEnum.Access,
                Service.Id: RequestServiceKnownIds.ONE_S
            } =>
            [
                GetRequesterSupervisorStage(request, false),
                GetItSupportExecutorsStage(),
                await GetItSupervisorStageByOptionAsync(KnownAccessOptions.ONE_S_SUPERVISOR),
            ],

            _ => [],
        };

        private static SaveApprovingStageCommand GetRequesterSupervisorStage(Request request, bool needAttachment = true)
        {
            if (!request.RequesterSupervisorId.HasValue)
            {
                throw new InvalidOperationException("Руководитель заявителя не заполнен");
            }

            return new(EmployeeOrGroup.FromEmployeeId(request.RequesterSupervisorId.Value), "Руководитель заявителя", needAttachment);
        }

        private static SaveApprovingStageCommand GetItSupportExecutorsStage()
            => new(EmployeeOrGroup.FromGroupId(ExecutionGroup.IT_SUPPORT_EXECUTORS_GROUP_ID), "ОТП ИС", false);

        private async Task<SaveApprovingStageCommand> GetItSupervisorStageByOptionAsync(string option, int programId = KrostProgramsIds.HELP_DESK, bool needAttachment = false)
            => await GetStageByOptionAsync("Руководитель ИС", option, programId, needAttachment);


        private async Task<SaveApprovingStageCommand> GetStageByOptionAsync(string stageName, string option, int programId = KrostProgramsIds.HELP_DESK, bool needAttachment = false)
        {
            var approver = await employeeRepository.GetByOptionAsync(option, KrostProgramsIds.HELP_DESK);
            ArgumentNullException.ThrowIfNull(approver);

            return new(EmployeeOrGroup.FromEmployeeId(approver.Id), stageName, needAttachment);
        }
    }
}
