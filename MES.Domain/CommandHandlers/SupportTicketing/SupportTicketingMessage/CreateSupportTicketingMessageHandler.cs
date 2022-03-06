using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Interfaces.SupportTicketing;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingMessage
{
    public class CreateSupportTicketingMessageHandler : IRequestHandler<CreateSupportTicketingMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingMessageRepository _repository;

        public CreateSupportTicketingMessageHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingMessageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSupportTicketingMessageCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SupportTicketingMessage>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
