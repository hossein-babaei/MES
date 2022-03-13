//using MediatR;
//using MES.Application.Library.PresentationNotifier;
//using MES.Domain.Base.Interfaces;
//using MES.Domain.Commands.Scheduler.SchedulerAction.Custom;
//using MES.Domain.Interfaces.Scheduler;
//using Microsoft.EntityFrameworkCore;
//using Quartz;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace MES.Domain.CommandHandlers.Scheduler.SchedulerAction.Custom
//{
//    public class EditSchedulerCustomHandler : IRequestHandler<EditSchedulerCustomCommand, List<PresentationNotifierModel>>
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly ISchedulerFactory _scheduler;
//        private readonly IPresentationNotifier _presentationNotifier;
//        private readonly ISchedulerActionRepository _schedulerActionRepository;
//        private readonly ISchedulerActionPlanRepository _schedulerActionPlanRepository;

//        public async Task<List<PresentationNotifierModel>> Handle(EditSchedulerCustomCommand request, CancellationToken cancellationToken)
//        {
//            var item = await _schedulerActionRepository.Get().Include(a => a.SchedulerActionPlans_SchedulerActionId).ThenInclude(a => a.SchedulerPlan).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));
//            if (item == null)
//                return NotFound();

//            request.BaseUrl = string.IsNullOrEmpty(request.BaseUrl) ? null : request.BaseUrl.EndsWith('/') ? request.BaseUrl : request.BaseUrl + "/";

//            item.ActionName = request.ActionName;
//            item.ActionType = request.ActionType;
//            item.BaseUrl = request.BaseUrl;
//            item.IsActive = request.IsActive;
//            item.IsSystemic = request.IsSystemic;
//            item.QueryString = request.QueryString;

//            var currentPlanIds = item.SchedulerActionPlans_SchedulerActionId.Select(a => a.SchedulerPlan.RowId).ToList();
//            var planIds = request.SelectedPlansId.Split(',');

//            var addedPlans = planIds.Where(a => !currentPlanIds.Contains(a)).ToList();
//            var removedPlans = currentPlanIds.Where(a => !planIds.Contains(a)).ToList();

//            if (addedPlans.Any())
//            {
//                var scheduler = await _scheduler.GetScheduler();

//                var addedPlan = await db.SchedulerPlan.Include(a => a.SchedulerActionPlans_SchedulerPlanId).Where(a => addedPlans.Contains(a.RowId)).ToListAsync();
//                foreach (var added in addedPlan)
//                {
//                    _schedulerActionPlanRepository.Add(new Models.Scheduler.SchedulerActionPlan
//                    {
//                        SchedulerActionId = item.Id,
//                        SchedulerPlanId = added.Id
//                    });

//                    Execute.AddJob(scheduler, added, item, added.SchedulerActionPlans_SchedulerPlanId.Single(a => a.SchedulerActionId.Equals(item.Id)));
//                }
//            }

//            if (removedPlans.Any())
//            {
//                var scheduler = await _scheduler.GetScheduler();

//                var removedPlanIds = await db.SchedulerPlan.AsNoTracking().Where(a => removedPlans.Contains(a.RowId)).Select(a => a.Id).ToListAsync();
//                var actionPlans = await db.SchedulerActionPlan.Where(a => removedPlanIds.Contains(a.SchedulerPlanId) && a.SchedulerActionId.Equals(item.Id)).ToListAsync();
//                foreach (var actionPlan in actionPlans)
//                {
//                    Execute.RemoveJob(scheduler, item.ActionName, actionPlan.Id);
//                }

//                db.RemoveRange(actionPlans.AsEnumerable());

//            }

//            _schedulerActionRepository.Update(item);

//            try
//            {
//                await db.SaveChangesAsync();

//                TempData.Put("Notification", _notification.GlobalSuccess());
//                return RedirectToAction(nameof(SchedulerAction));
//            }
//            catch (Exception e)
//            {
//                TempData.Put("Notification", _notification.GlobalException(e));
//            }
//        }
//    }
//}
