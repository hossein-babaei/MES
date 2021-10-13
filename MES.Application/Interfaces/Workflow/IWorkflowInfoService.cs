using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowInfoService : IService<WorkflowInfo, WorkflowInfoViewModel, CreateWorkflowInfoCommand, EditWorkflowInfoCommand, DeleteWorkflowInfoCommand>
    {
    }
}
