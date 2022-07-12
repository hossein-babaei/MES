using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.DTO;
using MES.Application.Library.Enums;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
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
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowStepService : Service<WorkflowStep, WorkflowStepViewModel, CreateWorkflowStepCommand, EditWorkflowStepCommand, DeleteWorkflowStepCommand>, IWorkflowStepService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly IWorkflowStepRepository _repository;

        public WorkflowStepService(IWorkflowStepRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowStepCommand(), new EditWorkflowStepCommand(), new DeleteWorkflowStepCommand())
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

        public async Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, WorkflowStepStatus previousStepStatus, string stepTitle, string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence)
        {
            return await _bus.SendCommand(new CreateWorkflowNextStepCommand
            {
                PreviousStepStatus = previousStepStatus,
                DataRowId = dataRowId,
                MessageAttachment = messageAttachment,
                MessageContent = messageContent,
                MessageTitle = messageTitle,
                ProcessTemplateId = processTemplateId,
                Receivers = receivers,
                StepData = StepData,
                StepTitle = stepTitle,
                ReturnToStepSequence = returnToStepSequence,
                UserId = userId
            });
        }

        public async Task<List<PresentationNotifierModel>> CreateNextStep(string dataRowId, long processTemplateId, string userId, int stepSequence, WorkflowStepStatus previousStepStatus, string stepTitle, string messageTitle, string messageContent, string messageAttachment, List<string> receivers, List<WorkflowStepDataDTO> StepData, int? returnToStepSequence)
        {
            return await _bus.SendCommand(new CreateWorkflowNextStepCommand
            {
                StepSequence = stepSequence,
                PreviousStepStatus = previousStepStatus,
                DataRowId = dataRowId,
                MessageAttachment = messageAttachment,
                MessageContent = messageContent,
                MessageTitle = messageTitle,
                ProcessTemplateId = processTemplateId,
                Receivers = receivers,
                StepData = StepData,
                StepTitle = stepTitle,
                ReturnToStepSequence = returnToStepSequence,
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

        public async Task<string> WorkflowStepDiagram(string messsageRowId)
        {
            var data = await _repository.WorkflowStepDiagrams(messsageRowId).AsNoTracking().OrderBy(a => a.Id).ToListAsync();
            StringBuilder sb = new();
            sb.AppendLine(@" flowchart LR
            direction TB
            subgraph B1
            direction RL
            1((id))  --> 2[(sasa)]
            end
            subgraph B2
            direction TB
            22 --> 33
            end




            subgraph STEP2
            subgraph B11
            direction RL
            111 --> 222
            end
            subgraph B22
            direction TB
            2222 --> 3333
            end
            end


            subgraph B111
            direction RL
            A111 --> A222
            end
            subgraph B222
            direction TB
            A2222 --> A3333
            end


            A <-..->B1

                2 --> 22

                B2 --> B11
                B11--> B22
                B22 --> B111
                B111 --> B222



                style A fill:#f9f,stroke:#333,stroke-width:4px
                style B1 fill:#bbf,stroke:#000,stroke-width:2px,color:#ff2,stroke-dasharray: 5 1
                style B2 fill:#bbf,stroke:#000,stroke-width:2px,color:#fff,stroke-dasharray: 5 5");
            return sb.ToString();
        }
    }
}
