using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.DTO;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Commands.Workflow.WorkflowStep.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowStepService : Service<WorkflowStep, WorkflowStepViewModel, CreateWorkflowStepCommand, EditWorkflowStepCommand, DeleteWorkflowStepCommand>, IWorkflowStepService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly IWorkflowStepRepository _repository;

        public WorkflowStepService(IWorkflowStepRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowStepCommand(), new EditWorkflowStepCommand(), new DeleteWorkflowStepCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, int stepSequence, string stepTitle, string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence)
        {
            return await _bus.SendCommand(new CreateWorkflowNextStepCommand
            {
                DataRowId = dataRowId,
                MessageAttachment = messageAttachment,
                MessageContent = messageContent,
                MessageTitle = messageTitle,
                ProcessTemplateId = processTemplateId,
                Receivers = receivers,
                StepData = StepData,
                StepTitle = stepTitle,
                ReturnToStepSequence = returnToStepSequence,
                StepSequence = stepSequence,
                UserId = userId
            });
        }

        public async Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, int stepSequence, string stepTitle, long functionId, long routeId, string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence)
        {
            return await _bus.SendCommand(new CreateWorkflowNextStepCommand
            {
                FunctionId = functionId,
                RouteId = routeId,
                DataRowId = dataRowId,
                MessageAttachment = messageAttachment,
                MessageContent = messageContent,
                MessageTitle = messageTitle,
                ProcessTemplateId = processTemplateId,
                Receivers = receivers,
                StepData = StepData,
                StepTitle = stepTitle,
                ReturnToStepSequence = returnToStepSequence,
                StepSequence = stepSequence,
                UserId = userId
            });
        }

        public async Task<List<MakeCategoryFromFunctionsViewModel>> MakeCategoryFromFunctions(string receiverUserId)
        {
            return await _repository.MakeCategoryFromFunctions(receiverUserId).Distinct().AsNoTracking().ProjectTo<MakeCategoryFromFunctionsViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<PresentationNotifierModel>> UpdateStatus(string dataRowId, long processTemplateId, string modifierUserId, int stepSequence, WorkflowStepStatus status)
        {
            return await _bus.SendCommand(new UpdateWorkflowStepStatusCommand
            {
                DataRowId = dataRowId,
                ModifierUserId = modifierUserId,
                ProcessTemplateId = processTemplateId,
                Status = status,
                StepSequence = stepSequence
            });
        }

        public async Task<List<WorkflowStepDiagramViewModel>> WorkflowStepDiagram(string messsageRowId)
        {
            return await _repository.WorkflowStepDiagrams(messsageRowId).AsNoTracking().ProjectTo<WorkflowStepDiagramViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Id).ToListAsync();
        }
    }
}
