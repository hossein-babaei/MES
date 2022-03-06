using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Interfaces.Scheduler;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerPlan
{
    public class CreateSchedulerPlanHandler : IRequestHandler<CreateSchedulerPlanCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _repository;

        public CreateSchedulerPlanHandler(IMapper mapper, IPresentationNotifier notifier, ISchedulerPlanRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSchedulerPlanCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Scheduler.SchedulerPlan>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
