using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter
{
    public class EditSupportTicketingSupporterHandler : IRequestHandler<EditSupportTicketingSupporterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterRepository _repository;

        public EditSupportTicketingSupporterHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingSupporterRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSupportTicketingSupporterCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SupportTicketingSupporter)_mapper.Map(request, item, typeof(EditSupportTicketingSupporterCommand), typeof(Models.SupportTicketingSupporter)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
