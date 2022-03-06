using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Interfaces.SupportTicketing;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingRoom
{
    public class CreateSupportTicketingRoomHandler : IRequestHandler<CreateSupportTicketingRoomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingRoomRepository _repository;

        public CreateSupportTicketingRoomHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingRoomRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSupportTicketingRoomCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SupportTicketingRoom>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
