using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter.Custom
{
    public class DropSupporterHandler : IRequestHandler<DropSupporterCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterRepository _repository;
        private readonly ISupportTicketingSupporterAccessRepository _supportTicketingSupporterAccessRepository;

        public DropSupporterHandler(IPresentationNotifier notifier, ISupportTicketingSupporterRepository repository, ISupportTicketingSupporterAccessRepository supportTicketingSupporterAccessRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _supportTicketingSupporterAccessRepository = supportTicketingSupporterAccessRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DropSupporterCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().Include(a => a.SupportTicketingSupporterAccesses_SupporterId).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));

            if (item == null)
            {
                _notifier.RaiseError("Error", ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            item.ValidTo = DateTime.Now;

            foreach (var a in item.SupportTicketingSupporterAccesses_SupporterId)
            {
                a.ValidTo = item.ValidTo;
                _supportTicketingSupporterAccessRepository.Update(a);
            }
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
