using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Interfaces.SupportTicketing;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporterAccess
{
    public class CreateSupportTicketingSupporterAccessHandler : IRequestHandler<CreateSupportTicketingSupporterAccessCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterAccessRepository _repository;

        public CreateSupportTicketingSupporterAccessHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingSupporterAccessRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSupportTicketingSupporterAccessCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SupportTicketingSupporterAccess>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
