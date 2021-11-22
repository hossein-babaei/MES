using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowRecipient.Custom;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowRecipient.Custom
{
    public class ChangeIsReadHandler : IRequestHandler<ChangeIsReadCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;

        public ChangeIsReadHandler(IPresentationNotifier notifier, IWorkflowRecipientRepository repository, IWorkflowMessageRepository messageRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(ChangeIsReadCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().FirstOrDefaultAsync(a => a.ReceiverUserId.Equals(request.ModifierId) &&
             a.MessageId.Equals(_messageRepository.Get().Where(a => a.RowId.Equals(request.RowId)).Select(a => a.Id).First()));

            if (item == null)
            {
                _notifier.RaiseError("", "");
                return await Task.FromResult(_notifier.GetAll());
            }

            item.IsRead = !item.IsRead;

            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
