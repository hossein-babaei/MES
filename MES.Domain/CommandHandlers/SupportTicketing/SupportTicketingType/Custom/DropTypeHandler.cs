using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType.Custom;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingType.Custom
{
    public class DropTypeHandler : IRequestHandler<DropTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingTypeRepository _repository;

        public DropTypeHandler(IPresentationNotifier notifier, ISupportTicketingTypeRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DropTypeCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().FirstAsync(a => a.RowId.Equals(request.RowId));
            item.ValidTo = DateTime.Now;

            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
