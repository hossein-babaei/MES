using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Interfaces.Scheduler;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerActionPlan
{
    public class EditSchedulerActionPlanHandler : IRequestHandler<EditSchedulerActionPlanCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerActionPlanRepository _repository;

        public EditSchedulerActionPlanHandler(IMapper mapper, IPresentationNotifier notifier, ISchedulerActionPlanRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSchedulerActionPlanCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Scheduler.SchedulerActionPlan)_mapper.Map(request, item, typeof(EditSchedulerActionPlanCommand), typeof(Models.Scheduler.SchedulerActionPlan)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
