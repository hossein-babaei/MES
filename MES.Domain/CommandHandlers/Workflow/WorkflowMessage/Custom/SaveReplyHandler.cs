using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessage.Custom;
using MES.Domain.Interfaces.Workflow;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage.Custom
{
    public class SaveReplyHandler : IRequestHandler<SaveReplyCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;

        public SaveReplyHandler(IPresentationNotifier notifier, IWorkflowRecipientRepository repository, IWorkflowMessageRepository messageRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(SaveReplyCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
