using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Interfaces.Scheduler;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerActionPlan
{
    public class CreateSchedulerActionPlanHandler : IRequestHandler<CreateSchedulerActionPlanCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerActionPlanRepository _repository;

        public CreateSchedulerActionPlanHandler(IMapper mapper, IPresentationNotifier notifier, ISchedulerActionPlanRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSchedulerActionPlanCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Scheduler.SchedulerActionPlan>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
