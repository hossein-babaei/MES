using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessage.Custom;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage.Custom
{
    public class SaveReplyHandler : IRequestHandler<SaveReplyCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageRepository _repository;

        public SaveReplyHandler(IPresentationNotifier notifier, IWorkflowMessageRepository repository)
        {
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
                WorkflowStepId = request.WorkflowStepId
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

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
