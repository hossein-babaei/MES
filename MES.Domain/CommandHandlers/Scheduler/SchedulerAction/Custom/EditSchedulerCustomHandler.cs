using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Scheduler;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Scheduler.SchedulerAction.Custom;
using MES.Domain.Interfaces.Scheduler;
using Microsoft.EntityFrameworkCore;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerAction.Custom
{
    public class EditSchedulerCustomHandler : IRequestHandler<EditSchedulerCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISchedulerFactory _scheduler;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _schedulerPlanRepository;
        private readonly ISchedulerActionRepository _schedulerActionRepository;
        private readonly ISchedulerActionPlanRepository _schedulerActionPlanRepository;

        public EditSchedulerCustomHandler(IUnitOfWork unitOfWork, ISchedulerFactory scheduler, IPresentationNotifier notifier, ISchedulerPlanRepository schedulerPlanRepository, ISchedulerActionRepository schedulerActionRepository, ISchedulerActionPlanRepository schedulerActionPlanRepository)
        {
            _unitOfWork = unitOfWork;
            _scheduler = scheduler;
            _notifier = notifier;
            _schedulerPlanRepository = schedulerPlanRepository;
            _schedulerActionRepository = schedulerActionRepository;
            _schedulerActionPlanRepository = schedulerActionPlanRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSchedulerCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _schedulerActionRepository.Get().Include(a => a.SchedulerActionPlans_SchedulerActionId).ThenInclude(a => a.SchedulerPlan).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));
            if (item == null)
            {
                _notifier.RaiseError("Error", ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            request.BaseUrl = string.IsNullOrEmpty(request.BaseUrl) ? null : request.BaseUrl.EndsWith('/') ? request.BaseUrl : request.BaseUrl + "/";

            item.ActionName = request.ActionName;
            item.ActionType = request.ActionType;
            item.BaseUrl = request.BaseUrl;
            item.IsActive = request.IsActive;
            item.IsSystemic = request.IsSystemic;
            item.QueryString = request.QueryString;

            var currentPlanIds = item.SchedulerActionPlans_SchedulerActionId.Select(a => a.SchedulerPlan.RowId).ToList();
            var planIds = request.SelectedPlansId.Split(',');

            var addedPlans = planIds.Where(a => !currentPlanIds.Contains(a)).ToList();
            var removedPlans = currentPlanIds.Where(a => !planIds.Contains(a)).ToList();

            if (addedPlans.Any())
            {
                var scheduler = await _scheduler.GetScheduler();

                var addedPlan = await _schedulerPlanRepository.Get().Include(a => a.SchedulerActionPlans_SchedulerPlanId).Where(a => addedPlans.Contains(a.RowId)).ToListAsync();
                foreach (var added in addedPlan)
                {
                    _schedulerActionPlanRepository.Add(new Models.Scheduler.SchedulerActionPlan
                    {
                        SchedulerActionId = item.Id,
                        SchedulerPlanId = added.Id
                    });

                    var actionPlan = added.SchedulerActionPlans_SchedulerPlanId.Single(a => a.SchedulerActionId.Equals(item.Id));
                    Execute.AddJob(scheduler,
                        new Application.Scheduler.Models.SchedulerPlan
                        {
                            DailyEveryEndingAtTime = added.DailyEveryEndingAtTime,
                            DailyEveryStartingAtTime = added.DailyEveryStartingAtTime,
                            DailyEveryTime = added.DailyEveryTime,
                            DailyEveryType = added.DailyEveryType,
                            DailyFrequenceType = added.DailyFrequenceType,
                            DailyOnceTime = added.DailyOnceTime,
                            DayOfMonth = added.DayOfMonth,
                            EndDate = added.EndDate,
                            Frequency = added.Frequency,
                            Id = added.Id,
                            IsActive = added.IsActive,
                            OneTimeOccurrenceTime = added.OneTimeOccurrenceTime,
                            RecursEvery = added.RecursEvery,
                            RowId = added.RowId,
                            RowVersion = added.RowVersion,
                            StartDate = added.StartDate,
                            Title = added.Title,
                            Type = added.Type,
                            Weekdays = added.Weekdays
                        },
                        new Application.Scheduler.Models.SchedulerAction
                        {
                            ActionName = item.ActionName,
                            ActionType = item.ActionType,
                            BaseUrl = item.BaseUrl,
                            Id = item.Id,
                            IsActive = item.IsActive,
                            IsSystemic = item.IsSystemic,
                            QueryString = item.QueryString,
                            RowId = item.RowId,
                            RowVersion = item.RowVersion,
                            UserId = item.UserId
                        },
                        new Application.Scheduler.Models.SchedulerActionPlan
                        {
                            Id = actionPlan.Id,
                            LastRun = actionPlan.LastRun,
                            RowId = actionPlan.RowId,
                            RowVersion = actionPlan.RowVersion,
                            SchedulerActionId = actionPlan.SchedulerActionId,
                            SchedulerPlanId = actionPlan.SchedulerPlanId
                        });
                }
            }

            if (removedPlans.Any())
            {
                var scheduler = await _scheduler.GetScheduler();

                var removedPlanIds = await _schedulerPlanRepository.Get().AsNoTracking().Where(a => removedPlans.Contains(a.RowId)).Select(a => a.Id).ToListAsync();
                var actionPlans = await _schedulerActionPlanRepository.Get().Where(a => removedPlanIds.Contains(a.SchedulerPlanId) && a.SchedulerActionId.Equals(item.Id)).ToListAsync();
                foreach (var actionPlan in actionPlans)
                {
                   Execute.RemoveJob(scheduler, item.ActionName, actionPlan.Id);
                }

                _schedulerActionPlanRepository.DeleteRange(actionPlans.AsEnumerable());

            }

            _schedulerActionRepository.Update(item);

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
