using AutoMapper;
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
    public class EditSupportTicketingSupporterAccessHandler : IRequestHandler<EditSupportTicketingSupporterAccessCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterAccessRepository _repository;

        public EditSupportTicketingSupporterAccessHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingSupporterAccessRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSupportTicketingSupporterAccessCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SupportTicketingSupporterAccess)_mapper.Map(request, item, typeof(EditSupportTicketingSupporterAccessCommand), typeof(Models.SupportTicketingSupporterAccess)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
