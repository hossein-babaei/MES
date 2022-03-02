using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;
        private readonly IWorkflowTempInfoRepository _tempInfoRepository;

        public CreateWorkflowNextStepHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, IWorkflowStepRepository repository, IWorkflowMessageRepository messageRepository, IWorkflowTempInfoRepository tempInfoRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
            _tempInfoRepository = tempInfoRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowNextStepCommand request, CancellationToken cancellationToken)
        {
            var workflowInfoId = await _tempInfoRepository.Get().AsNoTracking().Where(a => a.DataRowId.Equals(request.DataRowId) && a.WorkflowProcessTemplateId.Equals(request.ProcessTemplateId))
                .Select(a => a.WorkflowInfoId).FirstOrDefaultAsync();

            var prevStep = await _repository.Get().AsNoTracking().Where(a => a.WorkflowInfoId.Equals(workflowInfoId)).OrderByDescending(a => a.Id).FirstOrDefaultAsync();
            if (request.PreviousStepStatus.HasValue)
            {
                prevStep.Status = request.PreviousStepStatus.Value;
                _repository.Update(prevStep);

                if (!request.StepSequence.HasValue)
                    request.StepSequence = prevStep.StepSequence;
            }

            var step = new Models.Workflow.WorkflowStep
            {
                ReturnToStepSequence = request.ReturnToStepSequence,
                CreateDateTime = DateTime.Now,
                CreatorId = request.UserId,
                ModifierId = request.UserId,
                Status = Application.Library.Enums.WorkflowStepStatus.InProgress,
                Title = request.StepTitle,
                WorkflowInfoId = workflowInfoId,
                StepSequence = request.StepSequence.Value,
                EntrySequence = prevStep.EntrySequence + 1,
                PreviousStepId = prevStep.Id,
                FunctionId = prevStep.FunctionId,
                RouteId = prevStep.RouteId,
                WorkflowStepDatas_WorkflowStepId = new List<Models.Workflow.WorkflowStepData>(),
                WorkflowMessages_WorkflowStepId = new List<Models.Workflow.WorkflowMessage>()
            };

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
                Recipients = new List<Models.Workflow.WorkflowRecipient>(),
                TreeId = "x"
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

            try
            {
                await _unitOfWork.CommitAsync();

                var prevMessageTreeId = await _messageRepository.Get().AsNoTracking().Where(a => a.WorkflowStepId.Equals(prevStep.Id)).OrderBy(a => a.Id).Select(a => a.TreeId).FirstAsync();
                msg.TreeId = $"{prevMessageTreeId}{msg.Id}/";
                _messageRepository.Update(msg);
            }
            catch (Exception)
            {
                _notifier.RaiseError("", "");
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
