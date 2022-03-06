using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoom
{
    public class CreateMessageRoomHandler : IRequestHandler<CreateMessageRoomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRoomRepository _repository;

        public CreateMessageRoomHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRoomRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageRoomCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Message.MessageRoom>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
