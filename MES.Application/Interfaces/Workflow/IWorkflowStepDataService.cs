using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowStepDataService : IService<WorkflowStepData, WorkflowStepDataViewModel, CreateWorkflowStepDataCommand, EditWorkflowStepDataCommand, DeleteWorkflowStepDataCommand>
    {
    }
}
