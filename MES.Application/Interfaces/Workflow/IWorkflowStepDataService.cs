using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowStepDataService : IService<WorkflowStepData, WorkflowStepDataViewModel, CreateWorkflowStepDataCommand, EditWorkflowStepDataCommand, DeleteWorkflowStepDataCommand>
    {
    }
}
