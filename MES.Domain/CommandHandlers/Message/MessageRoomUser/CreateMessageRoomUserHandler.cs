using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoomUser
{
    public class CreateMessageRoomUserHandler : IRequestHandler<CreateMessageRoomUserCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRoomUserRepository _repository;

        public CreateMessageRoomUserHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRoomUserRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageRoomUserCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Message.MessageRoomUser>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
