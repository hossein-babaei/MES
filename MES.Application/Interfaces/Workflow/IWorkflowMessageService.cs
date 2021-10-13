using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowMessageService : IService<WorkflowMessage, WorkflowMessageViewModel, CreateWorkflowMessageCommand, EditWorkflowMessageCommand, DeleteWorkflowMessageCommand>
    {
    }
}
