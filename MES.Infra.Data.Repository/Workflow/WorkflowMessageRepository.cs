using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;
using MES.Application.Library.Extenstions;
using System.Collections.Generic;
using System.Linq;
using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.Workflow.WorkflowMessage;
using Microsoft.EntityFrameworkCore;
using MES.Application.Library.PresentationNotifier;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowMessageRepository : Repository<WorkflowMessage>, IWorkflowMessageRepository
    {
        public WorkflowMessageRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, WorkflowMessage workflowMessage)
        {
           return new List<PresentationNotifierModel>();
        }

        public IQueryable<GetWorkflowMessageSidebarCommand> GetWorkflowSidebarMessages(string userId, string requestType, string categoryRowId, string status, bool isDone)
        {
            //WorkflowSystemicCategory

            var db = _dbFactory.DbContext;

            if (requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("SentMails").ToString()))
            {
                return db.SystemMail.Include(a => a.ApplicationUser).Where(a => a.SenderUserId.Equals(userId)).Select(a => new GetWorkflowMessageSidebarCommand
                {
                    Attachment = a.Attachment,
                    Id = a.Id,
                    RelatedMessageId = null,
                    IsDeleted = false,
                    IsDone = true,
                    IsRead = true,
                    MessageTime = a.SendDateTime,
                    SenderName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname,
                    Title = a.Subject,
                    Type = WorkflowMessageType.Workflow,
                    WorkflowStepId = -1,
                    TotalItemCount = db.SystemMail.Count(a => a.SenderUserId.Equals(userId)),
                    RowId = a.RowId
                });
            }
            else
            {
                var query = from a in db.WorkflowMessage
                            join b in db.WorkflowRecipient on a.Id equals b.MessageId
                            join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                            join d in db.ApplicationUser on c.CreatorId equals d.Id
                            join r in db.SystemSecurityRoutes on c.RouteId equals r.Id
                            join stepData in db.WorkflowStepData on c.Id equals stepData.WorkflowStepId
                            join e in db.WorkflowMessageCategory on b.CategoryId equals e.Id into ex
                            from ee in ex.DefaultIfEmpty()
                            where stepData.PropertyType.Equals(WorkflowStepDataPropType.RowId) && (
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Deleted").ToString()) ? b.IsDeleted && b.ReceiverUserId.Equals(userId) :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Sent").ToString()) ? c.CreatorId.Equals(userId) && !b.IsDeleted && !b.ReceiverUserId.Equals(userId) :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString()) ? b.ReceiverUserId.Equals(userId) && !b.IsDeleted /*&& !c.CreatorId.Equals(userId)*/ :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("FunctionRowId").ToString()) ? !b.CategoryId.HasValue && c.FunctionId.Equals(db.SystemFunction.Where(a => a.RowId.Equals(categoryRowId)).Select(a => a.Id).First()) && b.ReceiverUserId.Equals(userId) && !b.IsDeleted :
                            ee.RowId.Equals(categoryRowId))
                            select new GetWorkflowMessageSidebarCommand
                            {
                                Route = string.IsNullOrEmpty(r.QueryString) ? "/" + r.ControllerName + "/" + r.ActionName +"/"+ stepData.PropertyValue : "/" + r.ControllerName + "/" + r.ActionName + "/" +  r.QueryString,
                                Attachment = a.Attachment,
                                Id = a.Id,
                                RelatedMessageId = a.RelatedMessageId,
                                IsDeleted = b.IsDeleted,
                                IsDone = a.IsDone,
                                IsRead = b.IsRead,
                                MessageTime = a.CreateDateTime,
                                SenderName = d.Firstname + " " + d.Lastname,
                                Title = a.Title,
                                Type = a.Type,
                                WorkflowStepId = a.WorkflowStepId,
                                TotalItemCount = (from f in db.WorkflowMessage
                                                  join g in db.WorkflowRecipient on f.Id equals g.MessageId
                                                  join h in db.WorkflowStep on f.WorkflowStepId equals h.Id
                                                  join j in db.WorkflowMessageCategory on g.CategoryId equals j.Id into jx
                                                  from jj in jx.DefaultIfEmpty()
                                                  where requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Deleted").ToString()) ? g.IsDeleted && g.ReceiverUserId.Equals(userId) :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Sent").ToString()) ? h.CreatorId.Equals(userId) && !g.IsDeleted && !g.ReceiverUserId.Equals(userId) :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString()) ? g.ReceiverUserId.Equals(userId) && !g.IsDeleted /*&& !c.CreatorId.Equals(userId)*/ :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("FunctionRowId").ToString()) ? !g.CategoryId.HasValue && h.FunctionId.Equals(db.SystemFunction.Where(a => a.RowId.Equals(categoryRowId)).Select(a => a.Id).First()) && g.ReceiverUserId.Equals(userId) && !g.IsDeleted :
                                                  jj.RowId.Equals(categoryRowId)
                                                  select new { f, g }).Where(o => status == "all" || (status.Equals("read") && o.g.IsRead) || (status.Equals("unread") && !o.g.IsRead)).Count(),
                                RowId = a.RowId
                            };

                if (requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Sent").ToString()))
                {

                    query = query.Union(from a in db.WorkflowMessage
                                        join b in db.WorkflowRecipient on a.Id equals b.MessageId
                                        join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                                        join d in db.ApplicationUser on c.CreatorId equals d.Id
                                        join r in db.SystemSecurityRoutes on c.RouteId equals r.Id
                                        join stepData in db.WorkflowStepData on c.Id equals stepData.WorkflowStepId
                                        where stepData.PropertyType.Equals(WorkflowStepDataPropType.RowId) &&
                                        (a.RelatedMessageId.HasValue && (from x in db.WorkflowRecipient where x.MessageId.Equals(a.RelatedMessageId) && x.ReceiverUserId.Equals(userId) select x.Id).Any())
                                        select new GetWorkflowMessageSidebarCommand
                                        {
                                            Route = string.IsNullOrEmpty(r.QueryString) ? "/" + r.ControllerName + "/" + r.ActionName + "/" + stepData.PropertyValue : "/" + r.ControllerName + "/" + r.ActionName + "/" + r.QueryString,
                                            Attachment = a.Attachment,
                                            Id = a.Id,
                                            RelatedMessageId = a.RelatedMessageId,
                                            IsDeleted = b.IsDeleted,
                                            IsDone = a.IsDone,
                                            IsRead = b.IsRead,
                                            MessageTime = a.CreateDateTime,
                                            SenderName = d.Firstname + " " + d.Lastname,
                                            Title = a.Title,
                                            Type = a.Type,
                                            WorkflowStepId = a.WorkflowStepId,
                                            TotalItemCount = (from f in db.WorkflowMessage
                                                              join g in db.WorkflowRecipient on f.Id equals g.MessageId
                                                              join h in db.WorkflowStep on f.WorkflowStepId equals h.Id
                                                              where f.RelatedMessageId.HasValue && (from y in db.WorkflowRecipient where y.MessageId.Equals(f.RelatedMessageId) && y.ReceiverUserId.Equals(userId) select y.Id).Any()
                                                              select new { f, g }).Where(o => status == "all" || (status.Equals("read") && o.g.IsRead) || (status.Equals("unread") && !o.g.IsRead)).Count(),
                                            RowId = a.RowId
                                        });
                }

                if (status.Equals("read"))
                    query = query.Where(a => a.IsRead);
                else if (status.Equals("unread"))
                    query = query.Where(a => !a.IsRead);

                if (isDone)
                    query = query.Where(a => a.IsDone);

                return query;
            }
        }

        public IQueryable<GetWorkflowMessageContentCommand> GetWorkflowMessageContent(string messageRowId, string type)
        {
            var db = _dbFactory.DbContext;

            if (type.Equals("Mail"))
            {
                return db.SystemMail.Include(a => a.ApplicationUser).Where(a => a.RowId.Equals(messageRowId)).Select(a => new GetWorkflowMessageContentCommand
                {
                    Attachment = a.Attachment,
                    IsDone = true,
                    MessageTime = a.SendDateTime,
                    Note = a.MailContent,
                    SenderAvatar = a.ApplicationUser.Avatar,
                    SenderName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname,
                    Title = a.Subject,
                    Type = WorkflowMessageType.Workflow,
                    RowId = a.RowId,
                    SenderId = a.SenderUserId,
                    RelatedMessageId = null
                });
            }
            else
            {
                var query = from a in db.WorkflowMessage
                            join b in db.WorkflowRecipient on a.Id equals b.MessageId
                            join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                            join d in db.ApplicationUser on c.CreatorId equals d.Id
                            join e in db.SystemSecurityRoutes on c.RouteId equals e.Id
                            join f in db.WorkflowStepData on c.Id equals f.WorkflowStepId
                            where a.RowId.Equals(messageRowId) && f.PropertyType.Equals(WorkflowStepDataPropType.RowId)
                            select new GetWorkflowMessageContentCommand
                            {
                                Id = a.Id,
                                WorkflowStepId = a.WorkflowStepId,
                                Attachment = a.Attachment,
                                IsDone = a.IsDone,
                                MessageTime = a.CreateDateTime,
                                Note = a.MessageContent,
                                SenderAvatar = d.Avatar,
                                SenderName = d.Firstname + " " + d.Lastname,
                                Title = a.Title,
                                Type = a.Type,
                                RowId = a.RowId,
                                SenderId = d.Id,
                                Route = string.IsNullOrEmpty(e.QueryString) ? $"/{e.ControllerName}/{e.ActionName}/{f.PropertyValue}" : $"/{e.ControllerName}/{e.ActionName}/{e.QueryString}",
                                RelatedMessageId = a.RelatedMessageId
                            };
                return query;
            }
        }

        public IQueryable<UnreadWorkflowMessageCountCommand> GetUnreadWorkflowMessageCount(string userId)
        {
            var db = _dbFactory.DbContext;
            return from a in db.WorkflowMessage
                   join b in db.WorkflowRecipient on a.Id equals b.MessageId
                   join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                   where b.ReceiverUserId.Equals(userId) && !b.IsRead && !b.IsDeleted /*&& !c.CreatorId.Equals(userId)*/
                   select new UnreadWorkflowMessageCountCommand
                   {
                       Id = a.Id
                   };
        }

        public IQueryable<GetWorkflowMessageSidebarCommand> GetWorkflowSidebarMessagesAsSearch(string userId, string requestType, string categoryRowId, string status, string searchCategory, string keyword, bool isDone)
        {
            var db = _dbFactory.DbContext;
            if (requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("SentMails").ToString()))
            {
                return db.SystemMail.Include(a => a.ApplicationUser).Where(a => a.SenderUserId.Equals(userId) && (a.Subject.Contains(keyword) || a.MailContent.Contains(keyword))).Select(a => new GetWorkflowMessageSidebarCommand
                {
                    Attachment = a.Attachment,
                    Id = a.Id,
                    RelatedMessageId = null,
                    IsDeleted = false,
                    IsDone = true,
                    IsRead = true,
                    MessageTime = a.SendDateTime,
                    SenderName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname,
                    Title = a.Subject,
                    Type = WorkflowMessageType.Workflow,
                    WorkflowStepId = -1,
                    TotalItemCount = db.SystemMail.Count(a => a.SenderUserId.Equals(userId)),
                    RowId = a.RowId
                });
            }
            else
            {
                var query = from a in db.WorkflowMessage
                            join b in db.WorkflowRecipient on a.Id equals b.MessageId
                            join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                            join d in db.ApplicationUser on c.CreatorId equals d.Id
                            join r in db.SystemSecurityRoutes on c.RouteId equals r.Id
                            join stepData in db.WorkflowStepData on c.Id equals stepData.WorkflowStepId
                            join e in db.WorkflowMessageCategory on b.CategoryId equals e.Id into ex
                            from ee in ex.DefaultIfEmpty()
                            where (a.Title.Contains(keyword) || a.MessageContent.Contains(keyword)) && stepData.PropertyType.Equals(WorkflowStepDataPropType.RowId) &&
                            (searchCategory.Equals("all") ? (b.IsDeleted && b.ReceiverUserId.Equals(userId)) || c.CreatorId.Equals(userId) || b.ReceiverUserId.Equals(userId) || ee.RowId.Equals(categoryRowId) :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Deleted").ToString()) ? b.IsDeleted && b.ReceiverUserId.Equals(userId) :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Sent").ToString()) ? c.CreatorId.Equals(userId) && !b.IsDeleted && !b.ReceiverUserId.Equals(userId) :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString()) ? b.ReceiverUserId.Equals(userId) && !b.IsDeleted /*&& !c.CreatorId.Equals(userId)*/ :
                            requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("FunctionRowId").ToString()) ? !b.CategoryId.HasValue && c.FunctionId.Equals(db.SystemFunction.Where(a => a.RowId.Equals(categoryRowId)).Select(a => a.Id).First()) && b.ReceiverUserId.Equals(userId) && !b.IsDeleted :
                            ee.RowId.Equals(categoryRowId))
                            select new GetWorkflowMessageSidebarCommand
                            {
                                Route = string.IsNullOrEmpty(r.QueryString) ? "/" + r.ControllerName + "/" + r.ActionName + "/" + stepData.PropertyValue : "/" + r.ControllerName + "/" + r.ActionName + "/" + r.QueryString,
                                Attachment = a.Attachment,
                                Id = a.Id,
                                RelatedMessageId = a.RelatedMessageId,
                                IsDeleted = b.IsDeleted,
                                IsDone = a.IsDone,
                                IsRead = b.IsRead,
                                MessageTime = a.CreateDateTime,
                                SenderName = d.Firstname + " " + d.Lastname,
                                Title = a.Title,
                                Type = a.Type,
                                WorkflowStepId = a.WorkflowStepId,
                                TotalItemCount = (from f in db.WorkflowMessage
                                                  join g in db.WorkflowRecipient on f.Id equals g.MessageId
                                                  join h in db.WorkflowStep on f.WorkflowStepId equals h.Id
                                                  join i in db.ApplicationUser on h.CreatorId equals i.Id
                                                  join j in db.WorkflowMessageCategory on g.CategoryId equals j.Id
                                                  where (f.Title.Contains(keyword) || f.MessageContent.Contains(keyword)) &&
                                                  (searchCategory.Equals("all") ? (g.IsDeleted && g.ReceiverUserId.Equals(userId)) || h.CreatorId.Equals(userId) || g.ReceiverUserId.Equals(userId) || j.RowId.Equals(categoryRowId) :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Deleted").ToString()) ? g.IsDeleted && g.ReceiverUserId.Equals(userId) :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Sent").ToString()) ? h.CreatorId.Equals(userId) && !g.IsDeleted && !g.ReceiverUserId.Equals(userId) :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString()) ? g.ReceiverUserId.Equals(userId) && !g.IsDeleted /*&& !c.CreatorId.Equals(userId)*/ :
                                                  requestType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("FunctionRowId").ToString()) ? !g.CategoryId.HasValue && h.FunctionId.Equals(db.SystemFunction.Where(a => a.RowId.Equals(categoryRowId)).Select(a => a.Id).First()) && g.ReceiverUserId.Equals(userId) && !g.IsDeleted :
                                                  j.RowId.Equals(categoryRowId))
                                                  select new { f, g }).Where(o => status == "all" || (status.Equals("read") && o.g.IsRead) || (status.Equals("unread") && !o.g.IsRead)).Count(),
                                RowId = a.RowId
                            };

                if (status.Equals("read"))
                    query = query.Where(a => a.IsRead);
                else if (status.Equals("unread"))
                    query = query.Where(a => !a.IsRead);

                if (isDone)
                    query = query.Where(a => a.IsDone);

                return query;
            }
        }

        public IQueryable<GetWorkflowMessageContentCommand> GetWorkflowMessageRelatedContents(long messageId, long stepId)
        {
            var db = _dbFactory.DbContext;

            var query = from a in db.WorkflowMessage
                        join b in db.WorkflowRecipient on a.Id equals b.MessageId
                        join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                        join d in db.ApplicationUser on c.CreatorId equals d.Id
                        join e in db.SystemSecurityRoutes on c.RouteId equals e.Id
                        join f in db.WorkflowStepData on c.Id equals f.WorkflowStepId
                        where a.WorkflowStepId.Equals(stepId) && a.Id < messageId && f.PropertyType.Equals(WorkflowStepDataPropType.RowId)
                        select new GetWorkflowMessageContentCommand
                        {
                            Id = a.Id,
                            WorkflowStepId = a.WorkflowStepId,
                            Attachment = a.Attachment,
                            IsDone = a.IsDone,
                            MessageTime = a.CreateDateTime,
                            Note = a.MessageContent,
                            SenderAvatar = d.Avatar,
                            SenderName = d.Firstname + " " + d.Lastname,
                            Title = a.Title,
                            Type = a.Type,
                            RowId = a.RowId,
                            SenderId = d.Id,
                            Route = string.IsNullOrEmpty(e.QueryString) ? $"/{e.ControllerName}/{e.ActionName}/{f.PropertyValue}" : $"/{e.ControllerName}/{e.ActionName}/{e.QueryString}",
                            RelatedMessageId = a.RelatedMessageId
                        };
            return query;
        }
    }
}
