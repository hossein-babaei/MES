using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Workflow.WorkflowMessage.Custom;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage.Custom
{
    public class SaveForwardHandler : IRequestHandler<SaveForwardCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageRepository _repository;

        public SaveForwardHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, IWorkflowMessageRepository repository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(SaveForwardCommand request, CancellationToken cancellationToken)
        {
            var prevMessage = await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(request.MessageId)).Select(a => new { a.TreeId, a.IsDone }).FirstAsync();

            var message = new Models.Workflow.WorkflowMessage
            {
                IsDone = prevMessage.IsDone,
                Attachment = request.Attachments,
                MessageContent = request.MessageContent,
                RelatedMessageId = request.MessageId,
                Title = request.Subject,
                Type = Application.Library.Enums.WorkflowMessageType.Forward,
                WorkflowStepId = request.WorkflowStepId,
                Recipients = new List<Models.Workflow.WorkflowRecipient>(),
                TreeId = "x"
            };

            List<string> receiverList = request.Receivers.Split(',').ToList();

            foreach (var receiver in receiverList)
            {
                message.Recipients.Add(new Models.Workflow.WorkflowRecipient
                {
                    IsDeleted = false,
                    IsRead = false,
                    WorkflowMessage = message,
                    ReceiverUserId = receiver
                });
            }

            _repository.Add(message);

            try
            {
                await _unitOfWork.CommitAsync();

                message.TreeId = $"{prevMessage}{message.Id}/";
                _repository.Update(message);
            }
            catch (Exception)
            {
                _notifier.RaiseError("", "");
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
