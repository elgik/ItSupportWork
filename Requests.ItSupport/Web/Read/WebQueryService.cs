using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using Microsoft.EntityFrameworkCore;
using Requests.ItSupport.Domain;
using Requests.ItSupport.Domain.Approvings;
using Requests.ItSupport.Domain.ChatMessages;
using Requests.ItSupport.Domain.Requests.Enum;
using Requests.ItSupport.Infrastructure;
using Requests.Shared.FileStorage.Dto;

namespace Requests.ItSupport.Application.Web.Read
{
    public class WebQueryService(ItSupportDbContext dbContext)
    {
        public async Task<LoadResult> GetRegisterQueryItemsAsync(GetRegisterGridItemsFilterDto filter)
        {
            var projectionQuery = dbContext.Requests
                .Where(s => s.Executor != null)
                .Where(s => filter.PeriodStart <= s.RequestDate && s.RequestDate < filter.PeriodEnd)
                .Where(s => s.StateId != RequestStateEnum.Draft)
                .Where(s => filter.WithArchived || !s.IsArchived)
                .Select(s => new RegisterGridItemDto
                {
                    Id = s.Id,
                    Number = s.Number,
                    RequestDate = s.RequestDate,
                    StateId = (int)s.StateId,
                    RequesterName = s.Requester!.Initials,
                    RequesterDepartment = s.Requester.OrganizationCode,
                    ObjectName = s.Object!.Name,
                    ServiceId = s.Service!.Id,
                    Subject = s.Subject,
                    Description = s.Description,
                    //SubjectDescription = s.Subject != null
                    //    ? s.Subject + " - " + s.Description
                    //    : s.Subject,
                    ExecutorIsGroup = s.Executor!.TypeId == EmployeeOrGroupTypeEnum.Group,
                    ExecutorName = s.Executor!.TypeId == EmployeeOrGroupTypeEnum.Employee
                        ? s.Executor.Employee!.Initials
                        : s.Executor.Group!.Name,

                    RequestTypeId = s.RequestTypeId,
                    ImportanceId = s.ImportanceId,
                    UpdatedByName = s.UpdatedByEmployee!.Initials,
                    UpdatedAt = s.UpdatedAt,
                    IsArchived = s.IsArchived,
                    AreMessagesExist = s.Messages.Any(s => s.ChatTypeId == ChatTypeEnum.RequesterChat),

                    CompletedAt = s.CompletedAt,
                    ExecutionCommentary = s.ExecutionCommentary,
                });

            return await DataSourceLoader.LoadAsync(projectionQuery, filter.LoadOptions);
        }

        public async Task<JournalCardDto> GetJournalCardDtoAsync(int id)
        {
            return await dbContext.Requests
                .Select(s => new JournalCardDto
                {
                    Id = s.Id,
                    Number = s.Number,
                    CreatedAt = s.CreatedAt,
                    StateId = s.StateId,
                    RequestTypeId = s.RequestTypeId,
                    ImportanceId = s.ImportanceId,
                    Subject = s.Subject,
                    Description = s.Description,
                    CreatedById = s.CreatedBy,
                    RequesterId = s.RequesterId,
                    ObjectId = s.ObjectId,
                    ServiceId = s.Service!.Id,
                    ModuleId = s.Module!.Id,
                    CopyAccessFromEmployeeId = s.CopyAccessFromEmployeeId,
                    IsWithoutSpecification = s.IsWithoutSpecification,
                    ExecutionCommentary = s.ExecutionCommentary,
                    Executor = s.Executor != null
                        ? new EmployeeOrGroupDto
                        {
                            TypeId = s.Executor.TypeId,
                            Id = s.Executor.TypeId == EmployeeOrGroupTypeEnum.Employee
                            ? s.Executor.EmployeeId
                            : s.Executor.GroupId,
                        }
                        : null,
                    IsArchived = s.IsArchived,
                    PlannedCompletionDate = s.PlannedCompletionDate,

                    Attachments = s.Attachments.Select(x => new FileInfoForClientDto
                    {
                        FileId = x.Id,
                        FileName = x.Name,
                        TypeId = x.TypeId,
                    }),

                    ApprovingStateId = s.CurrentApproving!.StateId,

                    ApprovingStages = s.CurrentApproving!.Stages.Select(x => new ApprovingStageWebDto()
                    {
                        Id = x.Id,
                        StateId = x.StateId,
                        Name = x.Name,
                        NeedAttachment = x.NeedAttachment,
                        Order = x.Order,
                        IsCurrentStage = x.StateId == ApprovingStageStateEnum.WaitingForApprove || x.StateId == ApprovingStageStateEnum.NeedAttachment,
                        Approver = new()
                        {
                            TypeId = x.Approver.TypeId,
                            Id = x.Approver.TypeId == EmployeeOrGroupTypeEnum.Employee
                                ? x.Approver.EmployeeId
                                : x.Approver.GroupId,
                        },
                        Attachment = x.Attachment != null
                            ? new()
                            {
                                Id = x.Attachment.Id,
                                Name = x.Attachment.Name,
                            }
                            : null,
                    }),
                })
                .SingleAsync(s => s.Id == id);
        }
    }
}
