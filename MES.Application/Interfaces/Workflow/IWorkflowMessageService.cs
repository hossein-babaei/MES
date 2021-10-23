using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowMessageService : IService<WorkflowMessage, WorkflowMessageViewModel, CreateWorkflowMessageCommand, EditWorkflowMessageCommand, DeleteWorkflowMessageCommand>
    {
        Task<WorkflowMessageContentViewModel> GetMessageContent(string messageRowId);
        Task<List<WorkflowMessageSidebarViewModel>> GetSidebar(int pageNumber, int pageSize, string userId, string categoryRowId, string status); 
    }
}
