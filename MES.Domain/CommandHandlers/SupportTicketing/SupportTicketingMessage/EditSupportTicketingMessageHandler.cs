using AutoMapper;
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
    public class EditSupportTicketingMessageHandler : IRequestHandler<EditSupportTicketingMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingMessageRepository _repository;

        public EditSupportTicketingMessageHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingMessageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSupportTicketingMessageCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SupportTicketingMessage)_mapper.Map(request, item, typeof(EditSupportTicketingMessageCommand), typeof(Models.SupportTicketingMessage)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
