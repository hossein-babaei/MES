using MES.Application.Library.DTO;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowStepService : IService<WorkflowStep, WorkflowStepViewModel, CreateWorkflowStepCommand, EditWorkflowStepCommand, DeleteWorkflowStepCommand>
    {
        public Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, int stepSequence, string stepTitle,
            string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence);

        public Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, WorkflowStepStatus previousStepStatus, string stepTitle,
            string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence);

        public Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, int stepSequence, WorkflowStepStatus previousStepStatus, string stepTitle,
            string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence);

        public Task<List<MakeCategoryFromFunctionsViewModel>> MakeCategoryFromFunctions(string receiverUserId);

        public Task<List<PresentationNotifierModel>> UpdateStatus(string dataRowId, long processTemplateId, string modifierUserId, int stepSequence, WorkflowStepStatus status);

        public Task<string> WorkflowStepDiagram(string messsageRowId);
    }
}
