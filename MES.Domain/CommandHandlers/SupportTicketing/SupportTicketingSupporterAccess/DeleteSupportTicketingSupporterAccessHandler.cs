using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporterAccess
{
    public class DeleteSupportTicketingSupporterAccessHandler : IRequestHandler<DeleteSupportTicketingSupporterAccessCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterAccessRepository _repository;

        public DeleteSupportTicketingSupporterAccessHandler(IPresentationNotifier notifier, ISupportTicketingSupporterAccessRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteSupportTicketingSupporterAccessCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
