using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Scheduler.SchedulerAction.Custom;
using MES.Domain.Interfaces.Scheduler;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerAction.Custom
{
    public class CreateSchedulerCustomHandler : IRequestHandler<CreateSchedulerCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _schedulerPlanRepository;
        private readonly ISchedulerActionRepository _schedulerActionRepository;

        public CreateSchedulerCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISchedulerPlanRepository schedulerPlanRepository, ISchedulerActionRepository schedulerActionRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _schedulerPlanRepository = schedulerPlanRepository;
            _schedulerActionRepository = schedulerActionRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSchedulerCustomCommand request, CancellationToken cancellationToken)
        {
            var item = new Models.Scheduler.SchedulerAction
            {
                ActionName = request.ActionName,
                ActionType = request.ActionType,
                BaseUrl = string.IsNullOrEmpty(request.BaseUrl) ? null : request.BaseUrl.EndsWith('/') ? request.BaseUrl : request.BaseUrl + "/",
                IsActive = request.IsActive,
                IsSystemic = request.IsSystemic,
                QueryString = request.QueryString,
                UserId = request.UserId
            };

            item.SchedulerActionPlans_SchedulerActionId = new List<Models.Scheduler.SchedulerActionPlan>();

            var planIds = request.SelectedPlansId.Split(',');
            var plans = await _schedulerPlanRepository.Get().AsNoTracking().Where(a => planIds.Contains(a.RowId)).Select(a => a.Id).ToListAsync();
            foreach (var planId in plans)
            {
                item.SchedulerActionPlans_SchedulerActionId.Add(new Models.Scheduler.SchedulerActionPlan
                {
                    SchedulerAction = item,
                    SchedulerPlanId = planId,
                });
            }

            _schedulerActionRepository.Add(item);

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                throw;
            }
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
