using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Interfaces.SupportTicketing;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingType
{
    public class CreateSupportTicketingTypeHandler : IRequestHandler<CreateSupportTicketingTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingTypeRepository _repository;

        public CreateSupportTicketingTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSupportTicketingTypeCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SupportTicketingType>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
