using MES.Application.Library.Enums;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowStepService : IService<WorkflowStep, WorkflowStepViewModel, CreateWorkflowStepCommand, EditWorkflowStepCommand, DeleteWorkflowStepCommand>
    {
        public Task<List<WorkflowStep>> UpdateStatus(string dataRowId, long processTemplateId, string modifierUserId, int stepSequence, WorkflowStepStatus status);
    }
}
