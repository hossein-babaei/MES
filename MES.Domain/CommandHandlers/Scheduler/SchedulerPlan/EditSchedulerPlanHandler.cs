using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Interfaces.Scheduler;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerPlan
{
    public class EditSchedulerPlanHandler : IRequestHandler<EditSchedulerPlanCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _repository;

        public EditSchedulerPlanHandler(IMapper mapper, IPresentationNotifier notifier, ISchedulerPlanRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSchedulerPlanCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Scheduler.SchedulerPlan)_mapper.Map(request, item, typeof(EditSchedulerPlanCommand), typeof(Models.Scheduler.SchedulerPlan)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
