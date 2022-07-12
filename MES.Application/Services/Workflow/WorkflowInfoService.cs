using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.DTO;
using MES.Application.Library.Enums;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Commands.Workflow.WorkflowInfo.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowInfoService : Service<WorkflowInfo, WorkflowInfoViewModel, CreateWorkflowInfoCommand, EditWorkflowInfoCommand, DeleteWorkflowInfoCommand>, IWorkflowInfoService
    {
        private readonly IMediatorHandler _bus;

        public WorkflowInfoService(IWorkflowInfoRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowInfoCommand(), new EditWorkflowInfoCommand(), new DeleteWorkflowInfoCommand())
        {
            _bus = bus;
        }

        public async Task<List<PresentationNotifierModel>> CloseWorkflow(string dataRowId, long processTemplateId, string userId)
        {
            return await _bus.SendCommand(new CloseWorkflowCommand
            {
                DataRowId = dataRowId,
                ProcessTemplateId = processTemplateId,
                UserId = userId
            });
        }

        public async Task<List<PresentationNotifierModel>> CloseWorkflow(string dataRowId, long processTemplateId, string userId, WorkflowStepStatus previousStepStatus)
        {
            return await _bus.SendCommand(new CloseWorkflowCommand
            {
                DataRowId = dataRowId,
                ProcessTemplateId = processTemplateId,
                UserId = userId,
                PreviousStepStatus = previousStepStatus
            });
        }

        public async Task<List<PresentationNotifierModel>> CreateWorkflow(long processTemplateId, string userId, string stepTitle, long functionId, long routeId, string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> stepData)
        {
            return await _bus.SendCommand(new CreateWorkflowCommand
            {
                FunctionId = functionId,
                MessageAttachment = messageAttachment,
                MessageContent = messageContent,
                MessageTitle = messageTitle,
                ProcessTemplateId = processTemplateId,
                Receivers = receivers,
                RouteId = routeId,
                StepData = stepData,
                StepTitle = stepTitle,
                UserId = userId
            });
        }
    }
}
