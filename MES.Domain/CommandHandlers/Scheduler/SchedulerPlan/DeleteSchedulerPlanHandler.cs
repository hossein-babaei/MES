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
    public class DeleteSchedulerPlanHandler : IRequestHandler<DeleteSchedulerPlanCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _repository;

        public DeleteSchedulerPlanHandler(IPresentationNotifier notifier, ISchedulerPlanRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteSchedulerPlanCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
