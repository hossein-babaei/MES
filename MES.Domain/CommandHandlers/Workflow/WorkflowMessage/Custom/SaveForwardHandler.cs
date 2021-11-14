using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessage.Custom;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage.Custom
{
    public class SaveForwardHandler : IRequestHandler<SaveForwardCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageRepository _repository;

        public SaveForwardHandler(IPresentationNotifier notifier, IWorkflowMessageRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(SaveForwardCommand request, CancellationToken cancellationToken)
        {
            var message = new Models.Workflow.WorkflowMessage
            {
                Attachment = request.Attachments,
                MessageContent = request.MessageContent,
                RelatedMessageId = request.MessageId,
                Title = request.Subject,
                Type = Application.Library.Enums.WorkflowMessageType.Forward,
                WorkflowStepId = request.WorkflowStepId,
                Recipients = new List<Models.Workflow.WorkflowRecipient>()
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

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
