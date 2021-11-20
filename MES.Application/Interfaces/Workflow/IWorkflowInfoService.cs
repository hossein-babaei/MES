using MES.Application.Library.DTO;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowInfoService : IService<WorkflowInfo, WorkflowInfoViewModel, CreateWorkflowInfoCommand, EditWorkflowInfoCommand, DeleteWorkflowInfoCommand>
    {
        public Task<List<PresentationNotifierModel>> CreateWorkflow(long processTemplateId, string userId, string stepTitle, long functionId, long routeId,
           string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> stepData);

        public Task<List<PresentationNotifierModel>> CloseWorkflow(string dataRowId, long processTemplateId, string userId);
        public Task<List<PresentationNotifierModel>> CloseWorkflow(string dataRowId, long processTemplateId, string userId, WorkflowStepStatus previousStepStatus);
    }
}
