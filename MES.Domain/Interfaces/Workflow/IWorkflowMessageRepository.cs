using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.Workflow.WorkflowMessage;
using MES.Domain.Models.Workflow;
using System.Linq;

namespace MES.Domain.Interfaces.Workflow
{
    public interface IWorkflowMessageRepository : IRepository<WorkflowMessage>
    {
        IQueryable<UnreadWorkflowMessageCountCommand> GetUnreadWorkflowMessageCount(string userId);
        IQueryable<GetWorkflowMessageContentCommand> GetWorkflowMessageContent(string messageRowId, string type);
        IQueryable<GetWorkflowMessageContentCommand> GetWorkflowMessageRelatedContents(long messageId, long stepId);
        IQueryable<GetWorkflowMessageSidebarCommand> GetWorkflowSidebarMessages(string userId, string requestType, string categoryRowId, string status, bool isDone);
        IQueryable<GetWorkflowMessageSidebarCommand> GetWorkflowSidebarMessagesAsSearch(string userId, string requestType, string categoryRowId, string status, string searchCategory, string keyword, bool isDone);
    }
}
