using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowStep.Custom;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowStep.Custom
{
    public class CreateWorkflowNextStepHandler : IRequestHandler<CreateWorkflowNextStepCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepRepository _repository;
        private readonly IWorkflowTempInfoRepository _tempInfoRepository;

        public CreateWorkflowNextStepHandler(IPresentationNotifier notifier, IWorkflowStepRepository repository, IWorkflowTempInfoRepository tempInfoRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _tempInfoRepository = tempInfoRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowNextStepCommand request, CancellationToken cancellationToken)
        {
            var workflowInfoId = await _tempInfoRepository.Get().AsNoTracking().Where(a => a.DataRowId.Equals(request.DataRowId) && a.WorkflowProcessTemplateId.Equals(request.ProcessTemplateId))
                .Select(a => a.WorkflowInfoId).FirstOrDefaultAsync();

            var step = new Models.Workflow.WorkflowStep
            {
                ReturnToStepSequence = request.ReturnToStepSequence,
                CreateDateTime = DateTime.Now,
                CreatorId = request.UserId,
                ModifierId = request.UserId,
                Status = Application.Library.Enums.WorkflowStepStatus.InProgress,
                Title = request.StepTitle,
                WorkflowInfoId = workflowInfoId,
                StepSequence = request.StepSequence,
                PreviousStepId = request.PrevStepId ?? _repository.Get().Where(a => a.WorkflowInfoId.Equals(workflowInfoId)).OrderByDescending(a => a.CreateDateTime).Select(a => a.Id).FirstOrDefault(),
                WorkflowStepDatas_WorkflowStepId = new List<Models.Workflow.WorkflowStepData>(),
                WorkflowMessages_WorkflowStepId = new List<Models.Workflow.WorkflowMessage>()
            };

            if (request.FunctionId.HasValue)
            {
                step.FunctionId = request.FunctionId.Value;
                step.RouteId = request.RouteId;
            }
            else
            {
                var prevStep = await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(step.PreviousStepId.Value)).Select(a => new { a.FunctionId, a.RouteId }).FirstOrDefaultAsync();

                step.FunctionId = prevStep.FunctionId;
                step.RouteId = prevStep.RouteId;
            }

            foreach (var stepData in request.StepData)
            {
                step.WorkflowStepDatas_WorkflowStepId.Add(new Models.Workflow.WorkflowStepData
                {
                    PropertyName = stepData.PropertyName,
                    PropertyType = stepData.PropertyType,
                    PropertyValue = stepData.PropertyValue,
                    WorkflowStep = step
                });
            }

            var msg = new Models.Workflow.WorkflowMessage
            {
                Attachment = request.MessageAttachment,
                WorkflowStep = step,
                CreateDateTime = DateTime.Now,
                IsDone = false,
                MessageContent = request.MessageContent,
                Title = request.MessageTitle,
                Type = Application.Library.Enums.WorkflowMessageType.Workflow,
                Recipients = new List<Models.Workflow.WorkflowRecipient>()
            };

            foreach (var receiver in request.Receivers)
            {
                msg.Recipients.Add(new Models.Workflow.WorkflowRecipient()
                {
                    IsDeleted = false,
                    IsRead = false,
                    ReceiverUserId = receiver,
                    WorkflowMessage = msg
                });
            }

            step.WorkflowMessages_WorkflowStepId.Add(msg);

            _repository.Add(step);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
