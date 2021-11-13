using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.Enums;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowStepService : Service<WorkflowStep, WorkflowStepViewModel, CreateWorkflowStepCommand, EditWorkflowStepCommand, DeleteWorkflowStepCommand>, IWorkflowStepService
    {
        public WorkflowStepService(IWorkflowStepRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowStepCommand(), new EditWorkflowStepCommand(), new DeleteWorkflowStepCommand())
        {
        }

        public async Task<List<WorkflowStep>> UpdateStatus(string dataRowId, long processTemplateId, string modifierUserId, int stepSequence, WorkflowStepStatus status)
        {
            throw new global::System.NotImplementedException();
        }
    }
}
