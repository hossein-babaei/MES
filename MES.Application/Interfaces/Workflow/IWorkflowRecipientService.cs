using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowRecipientService : IService<WorkflowRecipient, WorkflowRecipientViewModel, CreateWorkflowRecipientCommand, EditWorkflowRecipientCommand, DeleteWorkflowRecipientCommand>
    {
    }
}
