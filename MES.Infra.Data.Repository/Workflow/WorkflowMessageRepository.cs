using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;
using MES.Application.Library.Extenstions;
using System.Collections.Generic;
using System.Linq;
using MES.Application.Library.Enums;
using MES.Domain.Commands.Workflow.WorkflowMessage;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowMessageRepository : Repository<WorkflowMessage>, IWorkflowMessageRepository
    {
        public WorkflowMessageRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, WorkflowMessage workflowMessage)
        {
           return true;
        }

        public IQueryable<GetWorkflowMessageSidebarCommand> GetWorkflowSidebarMessages(string userId, string categoryRowId)
        {
            //WorkflowSystemicCategory

            var db = _dbFactory.DbContext;
            var query = from a in db.WorkflowMessage
                        join b in db.WorkflowRecipient on a.Id equals b.MessageId
                        join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                        join d in db.ApplicationUser on c.CreatorId equals d.Id
                        join e in db.WorkflowMessageCategory on b.CategoryId equals e.Id
                        where categoryRowId.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Deleted")) ? b.IsDeleted :
                        categoryRowId.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Sent")) ? c.CreatorId.Equals(userId) :
                        categoryRowId.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox")) ? b.ReceiverUserId.Equals(userId) :
                        e.RowId.Equals(categoryRowId)
                        select new GetWorkflowMessageSidebarCommand 
                        {
                            Attachment = a.Attachment,
                            Id = a.Id,
                            IsDeleted = b.IsDeleted,
                            IsDone = a.IsDone,
                            IsRead = b.IsRead,
                            MessageTime = c.CreateDateTime,
                            Note = a.Note,
                            SenderAvatar = d.Avatar,
                            SenderName = d.Firstname + " " + d.Lastname,
                            Title = a.Title,
                            Type = a.Type,
                            WorkflowStepId = a.WorkflowStepId,
                            RowId = a.RowId
                        };
            return query;
        }
    }
}
