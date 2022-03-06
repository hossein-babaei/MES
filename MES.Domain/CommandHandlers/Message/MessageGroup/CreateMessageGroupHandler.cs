using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageGroup
{
    public class CreateMessageGroupHandler : IRequestHandler<CreateMessageGroupCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageGroupRepository _repository;

        public CreateMessageGroupHandler(IMapper mapper, IPresentationNotifier notifier, IMessageGroupRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageGroupCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Message.MessageGroup>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
