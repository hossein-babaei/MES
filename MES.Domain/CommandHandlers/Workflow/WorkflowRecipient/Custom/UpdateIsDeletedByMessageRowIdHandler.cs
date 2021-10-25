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
    public class UpdateIsDeletedByMessageRowIdHandler : IRequestHandler<UpdateIsDeletedByMessageRowIdCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;

        public UpdateIsDeletedByMessageRowIdHandler(IPresentationNotifier notifier, IWorkflowRecipientRepository repository, IWorkflowMessageRepository messageRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(UpdateIsDeletedByMessageRowIdCommand request, CancellationToken cancellationToken)
        {
            var messageId = await _messageRepository.Get().AsNoTracking().Where(a => a.RowId.Equals(request.MessageRowId)).Select(a => a.Id).FirstOrDefaultAsync();
            var itemToUpdate = await _repository.Get().FirstOrDefaultAsync(a => a.MessageId.Equals(messageId) && a.ReceiverUserId.Equals(request.ReceiverId));
            itemToUpdate.IsDeleted = true;

            _repository.Update(itemToUpdate);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
