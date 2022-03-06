using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.Message;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.Message
{
    public class CreateMessageHandler : IRequestHandler<CreateMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRepository _repository;

        public CreateMessageHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Message.Message>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
