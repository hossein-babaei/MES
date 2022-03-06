using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Interfaces.Scheduler;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerAction
{
    public class CreateSchedulerActionHandler : IRequestHandler<CreateSchedulerActionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerActionRepository _repository;

        public CreateSchedulerActionHandler(IMapper mapper, IPresentationNotifier notifier, ISchedulerActionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSchedulerActionCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Scheduler.SchedulerAction>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
