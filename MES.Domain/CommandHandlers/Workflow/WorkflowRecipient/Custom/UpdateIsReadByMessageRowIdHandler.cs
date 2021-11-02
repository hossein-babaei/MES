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
    public class UpdateIsReadByMessageRowIdHandler : IRequestHandler<UpdateIsReadByMessageRowIdCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;

        public UpdateIsReadByMessageRowIdHandler(IPresentationNotifier notifier, IWorkflowRecipientRepository repository, IWorkflowMessageRepository messageRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(UpdateIsReadByMessageRowIdCommand request, CancellationToken cancellationToken)
        {
            var itemToUpdate = await _repository.Get().FirstOrDefaultAsync(a => a.ReceiverUserId.Equals(request.ReceiverId) &&
            a.MessageId.Equals(_messageRepository.Get().Where(a => a.RowId.Equals(request.MessageRowId)).Select(a => a.Id).First()));

            if (itemToUpdate != null)
            {
                itemToUpdate.IsRead = true;

                _repository.Update(itemToUpdate);
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
