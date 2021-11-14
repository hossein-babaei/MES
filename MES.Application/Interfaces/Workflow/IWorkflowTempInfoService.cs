using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowTempInfo;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowTempInfoService : IService<WorkflowTempInfo, WorkflowTempInfoViewModel, CreateWorkflowTempInfoCommand, EditWorkflowTempInfoCommand, DeleteWorkflowTempInfoCommand>
    {
    }
}
