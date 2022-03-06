using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingType
{
    public class EditSupportTicketingTypeHandler : IRequestHandler<EditSupportTicketingTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingTypeRepository _repository;

        public EditSupportTicketingTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSupportTicketingTypeCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SupportTicketingType)_mapper.Map(request, item, typeof(EditSupportTicketingTypeCommand), typeof(Models.SupportTicketingType)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
