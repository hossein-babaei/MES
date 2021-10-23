using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.Workflow.WorkflowMessage;
using MES.Domain.Models.Workflow;
using System.Linq;

namespace MES.Domain.Interfaces.Workflow
{
    public interface IWorkflowMessageRepository : IRepository<WorkflowMessage>
    {
        IQueryable<GetWorkflowMessageSidebarCommand> GetWorkflowSidebarMessages(string userId, string categoryRowId, string status);
        IQueryable<GetWorkflowMessageContentCommand> GetWorkflowMessageContent(string messageRowId);
    }
}
