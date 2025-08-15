using Requests.Shared.Core;
using Requests.Shared.Employee;
using Requests.Shared.FileStorage;

namespace Requests.Shared.Approving
{
    public class ApprovingService<TEmployee, TAttachmentRepository>(
        IEmployeeRepository<TEmployee> employeeRepository,
        TAttachmentRepository attachmentRepository,
        IAttachmentService<TAttachmentRepository> attachmentService,
        IApprovingRepository approvingRepository,
        IApprovingStageRepository approvingStageRepository) : IApprovingService<TEmployee, TAttachmentRepository>
        where TEmployee : IEmployee
        where TAttachmentRepository : IAttachmentRepository
    {
        public async Task<T> CreateAsync<T>(IEntity entity, IEnumerable<SaveApprovingStageCommand> stagesDtos)
            where T : AbstractApproving, new()
        {
            if (!stagesDtos.Any())
            {
                throw new InvalidOperationException("Нельзя создать согласование без этапов");
            }

            var approving = new T
            {
                EntityId = entity.Id
            };

            await AddNewStagesToApprovingAsync(approving, stagesDtos);

            await approvingRepository.CreateAsync(approving);

            return approving;
        }

        public async Task UpdateStagesStructureAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stagesDtos)
        {
            var validDtos = stagesDtos.Where(s => s.ApproverId.HasValue);

            approving.RemoveStages(stage => !validDtos.Any(s => s.Id == stage.Id));

            approving.Stages
                .Join(validDtos, stage => stage.Id, dto => dto.Id, (stage, dto) => (stage, dto))
                .ToList()
                .ForEach(tuple => tuple.stage.NeedAttachment = tuple.dto.NeedAttachment);

            await AddNewStagesToApprovingAsync(approving, stagesDtos);
        }

        public async Task UpdateStagesAttachmentsAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stagesDtos)
        {
            var join = approving.Stages.Join(
                stagesDtos, 
                stage => stage.Id, 
                dto => dto.Id, 
                (stage, dto) => (stage, dto));

            foreach(var (stage, dto) in join)
            {
                stage.Attachment = await GetAttachmentAsync(stage, dto);
            }
        }

        public async Task UpdateStagesApproversAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stagesDtos)
        {
            var dtosWithValidApprovers = stagesDtos.Where(s => s.ApproverId.HasValue);

            var approvers = (await employeeRepository.GetManyAsync(dtosWithValidApprovers.Select(s => s.ApproverId!.Value)))
                .OfType<IEmployee>();

            var join = approving.Stages
                .Where(s => s.StateId is ApprovingStageStateEnum.WaitingForApprove or ApprovingStageStateEnum.QueueForApprove)
                .Join(
                    dtosWithValidApprovers,
                    stage => stage.Id,
                    dto => dto.Id,
                    (stage, dto) => (stage, dto));

            foreach (var (stage, dto) in join)
            {
                // TODO: Смену согласующего необходимо как-то обыгрывать
                stage.Approver = approvers.Single(s => s.Id == dto.ApproverId);
            }
        }

        public async Task ApproveCurrentStageAsync(AbstractApproving approving, int whoId, string stageApproverPassword)
        {
            var stage = approving.CurrentStage
                ?? throw new InvalidOperationException("Нет этапов для согласования");

            await ValidateSignatureAsync(stage.Approver, whoId, stageApproverPassword);

            stage.Approve(whoId);
        }

        public async Task RejectCurrentStageAsync(AbstractApproving approving, int whoId, string stageApproverPassword)
        {
            var stage = approving.CurrentStage
                ?? throw new InvalidOperationException("Нет этапов для согласования");

            await ValidateSignatureAsync(stage.Approver, whoId, stageApproverPassword);

            stage.Reject(whoId);
        }

        private async Task ValidateSignatureAsync(IEmployee stageApprover, int whoId, string stageApproverPassword)
        {
            var whoApproves = await employeeRepository.GetWithRelatedEmployeesAsync(whoId)
                ?? throw new InvalidOperationException("Некорректный согласующий");

            // Согласовать может тот, кто указан в этапе, либо тот, кто является секретарём указанного в этапе
            var canApprove = whoApproves.Id == stageApprover.Id || whoApproves
                .GetSupervisors()
                .Any(s => s.Id == stageApprover.Id);
            // Обратите внимание, что пароль используется того, кто указан в этапе. А не того, кто непосредственно согласует (нажимает кнопку)
            var validPassword = stageApprover.Password == stageApproverPassword;

            if (!canApprove || !validPassword)
            {
                throw new InvalidOperationException("Ошибка при согласовании этапа. Недостаточно прав или некорректный пароль");
            }
        }

        private async Task AddNewStagesToApprovingAsync(AbstractApproving approving, IEnumerable<SaveApprovingStageCommand> stageDtos)
        {
            var validDtos = stageDtos
                .Where(s => !s.Id.HasValue && s.ApproverId.HasValue);

            var approvers = (await employeeRepository.GetManyAsync(validDtos.Select(s => s.ApproverId!.Value)))
                .OfType<IEmployee>();

            var newStages = new List<ApprovingStage>();

            foreach (var (dto, approver) in validDtos.Join(approvers, dto => dto.ApproverId!.Value, approver => approver.Id, (dto, approver) => (dto, approver)))
            {
                var newStage = approving.MakeNewStage(approver, dto.Name, dto.NeedAttachment);
                newStages.Add(newStage);
            }

            await approvingStageRepository.CreateManyAsync(newStages);
        }

        private async Task<Attachment?> GetAttachmentAsync(ApprovingStage stage, SaveApprovingStageCommand dto)
        {
            if (stage.Attachment != null && dto.Attachment != null && stage.Attachment.Id == dto.Attachment.Id)
            {
                return stage.Attachment;
            }

            return dto.Attachment switch
            {
                null => null,
                { Id: not null } => await attachmentRepository.GetByIdAsync(dto.Attachment.Id.Value),
                { Id: null, Content: not null, Name: not null } => await attachmentService.CreateAsync(dto.Attachment),
                _ => stage.Attachment,
            };
        }
    }
}
