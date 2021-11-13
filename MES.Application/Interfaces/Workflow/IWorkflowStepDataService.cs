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
        public Task<List<PresentationNotifierModel>> CreateWorkflowStep(string dataRowId, long processTemplateId, string userId, int stepSequence, long? prevStepId, string stepTitle,
            string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<KeyValuePair<string, string>> stepData, int? returnToStepSequence);

        public Task<List<PresentationNotifierModel>> CreateWorkflowStep(string dataRowId, long processTemplateId, string userId, int stepSequence, long? prevStepId, string stepTitle, long functionId,
            long routeId, string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<KeyValuePair<string, string>> stepData, int? returnToStepSequence);
    }
}
