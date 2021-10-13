using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowStepService : IService<WorkflowStep, WorkflowStepViewModel, CreateWorkflowStepCommand, EditWorkflowStepCommand, DeleteWorkflowStepCommand>
    {
    }
}
