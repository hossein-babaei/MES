using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Workflow.WorkflowInfo.Custom;
using MES.Domain.Interfaces.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowInfo.Custom
{
    public class CreateWorkflowHandler : IRequestHandler<CreateWorkflowCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowInfoRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;

        public CreateWorkflowHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, IWorkflowInfoRepository repository, IWorkflowMessageRepository messageRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowCommand request, CancellationToken cancellationToken)
        {
            var wf = new Models.Workflow.WorkflowInfo
            {
                CreateDateTime = DateTime.Now,
                LastModifiedDateTime = DateTime.Now,
                CreatorId = request.UserId,
                IsClosed = false,
                WorkflowProcessTemplateId = request.ProcessTemplateId,
                WorkflowSteps_WorkflowInfoId = new List<Models.Workflow.WorkflowStep>()
            };

            wf.WorkflowTempInfo_WorkflowInfoId = new Models.Workflow.WorkflowTempInfo
            {
                WorkflowInfo = wf,
                WorkflowProcessTemplateId = request.ProcessTemplateId,
                DataRowId = request.StepData.Single(a => a.PropertyType.Equals(WorkflowStepDataPropType.RowId)).PropertyValue
            };

            var step = new Models.Workflow.WorkflowStep
            {
                CreateDateTime = DateTime.Now,
                CreatorId = request.UserId,
                FunctionId = request.FunctionId,
                RouteId = request.RouteId,
                Title = request.StepTitle,
                StepSequence = 1,
                EntrySequence = 1,
                Status = WorkflowStepStatus.InProgress,
                WorkflowInfo = wf,
                WorkflowStepDatas_WorkflowStepId = new List<Models.Workflow.WorkflowStepData>(),
                WorkflowMessages_WorkflowStepId = new List<Models.Workflow.WorkflowMessage>()
            };
            wf.WorkflowSteps_WorkflowInfoId.Add(step);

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

            var message = new Models.Workflow.WorkflowMessage
            {
                Attachment = request.MessageAttachment,
                CreateDateTime = DateTime.Now,
                IsDone = false,
                MessageContent = request.MessageContent,
                Title = request.MessageTitle,
                WorkflowStep = step,
                Type = WorkflowMessageType.Workflow,
                TreeId = "x",
                Recipients = new List<Models.Workflow.WorkflowRecipient>()
            };

            step.WorkflowMessages_WorkflowStepId.Add(message);

            foreach (var receiver in request.Receivers)
            {
                message.Recipients.Add(new Models.Workflow.WorkflowRecipient
                {
                    IsDeleted = false,
                    IsRead = false,
                    WorkflowMessage = message,
                    ReceiverUserId = receiver
                });
            }

            _repository.Add(wf);

            try
            {
                await _unitOfWork.CommitAsync();

                message.TreeId = $"/{message.Id}/";
                _messageRepository.Update(message);
            }
            catch (Exception e)
            {
                _notifier.RaiseError("", e.Message);
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
