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
    public class SaveReplyHandler : IRequestHandler<SaveReplyCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageRepository _repository;

        public SaveReplyHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, IWorkflowMessageRepository repository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(SaveReplyCommand request, CancellationToken cancellationToken)
        {
            var message = new Models.Workflow.WorkflowMessage
            {
                Attachment = request.Attachments,
                MessageContent = request.MessageContent,
                RelatedMessageId = request.MessageId,
                Title = request.Subject,
                Type = Application.Library.Enums.WorkflowMessageType.Reply,
                WorkflowStepId = request.WorkflowStepId,
                TreeId = "x"
            };

            message.Recipients = new List<Models.Workflow.WorkflowRecipient>
            {
                new Models.Workflow.WorkflowRecipient
                {
                    IsDeleted = false,
                    IsRead = false,
                    WorkflowMessage = message,
                    ReceiverUserId = request.ReceiverId
                }
            };

            _repository.Add(message);

            try
            {
                await _unitOfWork.CommitAsync();

                var prevMessageTreeId = await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(request.MessageId)).Select(a => a.TreeId).FirstAsync();
                message.TreeId = $"{prevMessageTreeId}{message.Id}/";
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
