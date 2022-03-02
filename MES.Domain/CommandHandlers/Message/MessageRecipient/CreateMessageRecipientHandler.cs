using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRecipient
{
    public class CreateMessageRecipientHandler : IRequestHandler<CreateMessageRecipientCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRecipientRepository _repository;

        public CreateMessageRecipientHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRecipientRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageRecipientCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Message.MessageRecipient>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
