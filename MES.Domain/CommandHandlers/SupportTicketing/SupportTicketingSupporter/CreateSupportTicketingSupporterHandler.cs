using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Interfaces.SupportTicketing;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter
{
    public class CreateSupportTicketingSupporterHandler : IRequestHandler<CreateSupportTicketingSupporterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterRepository _repository;

        public CreateSupportTicketingSupporterHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingSupporterRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSupportTicketingSupporterCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SupportTicketingSupporter>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
