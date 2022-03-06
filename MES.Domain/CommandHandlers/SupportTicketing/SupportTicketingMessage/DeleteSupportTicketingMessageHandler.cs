using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingMessage
{
    public class DeleteSupportTicketingMessageHandler : IRequestHandler<DeleteSupportTicketingMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingMessageRepository _repository;

        public DeleteSupportTicketingMessageHandler(IPresentationNotifier notifier, ISupportTicketingMessageRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteSupportTicketingMessageCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
