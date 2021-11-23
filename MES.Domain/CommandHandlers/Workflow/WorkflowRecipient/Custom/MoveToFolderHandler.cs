using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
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
    public class MoveToFolderHandler : IRequestHandler<MoveToFolderCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;
        private readonly IWorkflowMessageCategoryRepository _categoryRepository;

        public MoveToFolderHandler(IPresentationNotifier notifier, IWorkflowRecipientRepository repository, IWorkflowMessageRepository messageRepository, IWorkflowMessageCategoryRepository categoryRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _messageRepository = messageRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(MoveToFolderCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().FirstOrDefaultAsync(a => a.ReceiverUserId.Equals(request.ModifierId) &&
                a.MessageId.Equals(_messageRepository.Get().Where(a => a.RowId.Equals(request.RowId)).Select(a => a.Id).First()), cancellationToken: cancellationToken);

            if (request.DestinationType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Deleted").ToString()))
            {
                item.IsDeleted = true;
                item.CategoryId = null;
                _repository.Update(item);
            }
            else if (request.DestinationType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString()))
            {
                item.IsDeleted = false;
                item.CategoryId = null;
                _repository.Update(item);
            }
            else if (request.DestinationType.Equals(EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("MessageCategoryRowId").ToString()))
            {
                var categoryId = await _categoryRepository.Get().Where(a => a.RowId.Equals(request.CategoryRowId)).Select(a => a.Id).FirstOrDefaultAsync(cancellationToken: cancellationToken);

                item.IsDeleted = false;
                item.CategoryId = categoryId;
                _repository.Update(item);
            }

            return await Task.FromResult(_notifier.GetAll());
        }
       
    }
}
