using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageUsersStatus
{
    public class CreateMessageUsersStatusHandler : IRequestHandler<CreateMessageUsersStatusCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageUsersStatusRepository _repository;

        public CreateMessageUsersStatusHandler(IMapper mapper, IPresentationNotifier notifier, IMessageUsersStatusRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageUsersStatusCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Message.MessageUsersStatus>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
