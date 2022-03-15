using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Scheduler;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Scheduler.SchedulerPlan.Custom;
using MES.Domain.Interfaces.Scheduler;
using Microsoft.EntityFrameworkCore;
using Quartz;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerPlan.Custom
{
    public class EditSchedulerPlanCustomHandler : IRequestHandler<EditSchedulerPlanCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISchedulerFactory _scheduler;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _repository;
        private readonly ISchedulerActionRepository _schedulerActionRepository;
        private readonly ISchedulerActionPlanRepository _schedulerActionPlanRepository;

        public EditSchedulerPlanCustomHandler(IUnitOfWork unitOfWork, ISchedulerFactory scheduler, IPresentationNotifier notifier, ISchedulerPlanRepository repository, ISchedulerActionRepository schedulerActionRepository, ISchedulerActionPlanRepository schedulerActionPlanRepository)
        {
            _unitOfWork = unitOfWork;
            _scheduler = scheduler;
            _notifier = notifier;
            _repository = repository;
            _schedulerActionRepository = schedulerActionRepository;
            _schedulerActionPlanRepository = schedulerActionPlanRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSchedulerPlanCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().Include(a => a.SchedulerActionPlans_SchedulerPlanId).ThenInclude(a => a.SchedulerAction).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));
            if (item == null)
            {
                _notifier.RaiseError("Error", ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                _notifier.RaiseError("Error", ErrorMessage.PleaseEnterTheTitle);
                return await Task.FromResult(_notifier.GetAll());
            }

            item.IsActive = request.IsActive;

            if (request.Type.Equals(SchedulerPlanTypes.OneTime))
            {
                if (string.IsNullOrEmpty(request.OneTimeOccurrenceTime))
                {
                    _notifier.RaiseError("Error", ErrorMessage.PleaseEnterValidDateAndTime);
                    return await Task.FromResult(_notifier.GetAll());
                }

                var date = request.OneTimeOccurrenceDate.Split('/');
                var time = request.OneTimeOccurrenceTime.Split(':');
                var d = new DateTime(Convert.ToInt32(date[0]), Convert.ToInt32(date[1]), Convert.ToInt32(date[2]), Convert.ToInt32(time[0]), Convert.ToInt32(time[1]), 0, CultureInfo.CurrentCulture.Calendar);


                item.Title = request.Title;
                item.Type = request.Type;
                item.OneTimeOccurrenceTime = d;
                item.StartDate = d;

                item.DailyEveryEndingAtTime = 0;
                item.DailyEveryStartingAtTime = 0;
                item.DailyEveryTime = 0;
                item.DailyEveryType = 0;
                item.DailyFrequenceType = 0;
                item.DailyOnceTime = 0;
                item.DayOfMonth = 0;
                item.EndDate = null;
                item.Frequency = 0;
                item.RecursEvery = 1;
                item.Weekdays = "";
            }
            else
            {
                if (request.RecursEvery < 1)
                {
                    _notifier.RaiseError("Error", ErrorMessage.RecursStepMustBeAPositiveNumberAndGreaterThanZero);
                    return await Task.FromResult(_notifier.GetAll());
                }

                item.Title = request.Title;
                item.Type = request.Type;
                item.Frequency = request.Frequency;
                item.RecursEvery = request.RecursEvery;
                item.DailyFrequenceType = request.DailyFrequenceType;
                item.Weekdays = request.Frequency.Equals(SchedulerPlanFrequency.Weekly) ? request.Weekdays : null;

                item.DayOfMonth = 0;
                item.DailyEveryType = 0;
                item.DailyEveryTime = 0;
                item.Frequency = 0;
                item.DailyEveryStartingAtTime = 0;
                item.DailyEveryEndingAtTime = 0;
                item.DailyOnceTime = 0;
                item.OneTimeOccurrenceTime = null;
                item.EndDate = null;


                if (request.DailyFrequenceType.Equals(SchedulerPlanDailyFrequence.OccursEvery))
                {
                    if (request.DailyEveryTime < 1)
                    {
                        _notifier.RaiseError("Error", ErrorMessage.TheDailyOccursTimeMustBeAPositiveNumberAndGreaterThanZero);
                        return await Task.FromResult(_notifier.GetAll());
                    }

                    if (request.Frequency.Equals(SchedulerPlanFrequency.Monthly))
                    {
                        if (request.DayOfMonth < 1 && request.DayOfMonth > 12)
                        {
                            _notifier.RaiseError("Error", ErrorMessage.TheDayOfTheMonthMustBeBetweenOneAndTwelve);
                            return await Task.FromResult(_notifier.GetAll());
                        }
                        else
                            item.DayOfMonth = request.DayOfMonth;
                    }

                    var startAt = request.DailyEveryStartingAtTime.Split(':');
                    var endAt = request.DailyEveryEndingAtTime.Split(':');

                    var startAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(startAt[0]), Convert.ToInt32(startAt[1]), 0);
                    var endAtDateTime = new DateTime(1, 1, 1, Convert.ToInt32(endAt[0]), Convert.ToInt32(endAt[1]), 0);
                    if (endAtDateTime <= startAtDateTime)
                    {
                        _notifier.RaiseError("Error", ErrorMessage.TheDailyStartTimeMustBeSmallerThanDailyEndTime);
                        return await Task.FromResult(_notifier.GetAll());
                    }

                    item.DailyEveryType = request.DailyEveryType;
                    item.DailyEveryTime = request.DailyEveryTime;
                    item.Frequency = request.Frequency;
                    item.DailyEveryStartingAtTime = (startAtDateTime.Hour * 60) + startAtDateTime.Minute;
                    item.DailyEveryEndingAtTime = (endAtDateTime.Hour * 60) + endAtDateTime.Minute;
                }
                else
                {
                    var dailyOnce = request.DailyOnceTime.Split(':');

                    item.DailyOnceTime = (Convert.ToInt32(dailyOnce[0]) * 60) + Convert.ToInt32(dailyOnce[1]);
                }

                var startDate = request.StartDate.Split('/');
                item.StartDate = new DateTime(Convert.ToInt32(startDate[0]), Convert.ToInt32(startDate[1]), Convert.ToInt32(startDate[2]), CultureInfo.CurrentCulture.Calendar);

                if (!string.IsNullOrEmpty(request.EndDate))
                {
                    var endDate = request.EndDate.Split('/');
                    item.EndDate = new DateTime(Convert.ToInt32(endDate[0]), Convert.ToInt32(endDate[1]), Convert.ToInt32(endDate[2]), CultureInfo.CurrentCulture.Calendar);
                    if (item.EndDate.Value < item.StartDate)
                    {
                        _notifier.RaiseError("Error", ErrorMessage.TheStartDateMustBeSmallerThanEndDate);
                        return await Task.FromResult(_notifier.GetAll());
                    }
                }
            }

            var currentActionIds = item.SchedulerActionPlans_SchedulerPlanId.Select(a => a.SchedulerAction.RowId).ToList();
            var actionIds = request.SelectedActionIds.Split(',');

            var addedActions = actionIds.Where(a => !currentActionIds.Contains(a)).ToList();
            var removedActions = currentActionIds.Where(a => !actionIds.Contains(a)).ToList();

            if (addedActions.Any())
            {
                var addedAction = await _schedulerActionRepository.Get().Where(a => addedActions.Contains(a.RowId)).ToListAsync();
                foreach (var added in addedAction)
                {
                    _schedulerActionPlanRepository.Add(new Models.Scheduler.SchedulerActionPlan
                    {
                        SchedulerActionId = added.Id,
                        SchedulerPlanId = item.Id
                    });
                }
            }

            if (removedActions.Any())
            {
                var scheduler = await _scheduler.GetScheduler();

                var removedActionIds = await _schedulerActionRepository.Get().AsNoTracking().Where(a => removedActions.Contains(a.RowId)).Select(a => new { a.Id, a.ActionName }).ToListAsync();
                var actionPlans = await _schedulerActionPlanRepository.Get().Where(a => removedActionIds.Select(a => a.Id).Contains(a.SchedulerActionId) && a.SchedulerPlanId.Equals(item.Id)).ToListAsync();
                foreach (var actionPlan in actionPlans)
                {
                    Execute.RemoveJob(scheduler, removedActionIds.Single(a => a.Id.Equals(actionPlan.SchedulerActionId)).ActionName, actionPlan.Id);
                }

                _schedulerActionPlanRepository.DeleteRange(actionPlans.AsEnumerable());

            }


            _repository.Update(item);

            try
            {

                await _unitOfWork.CommitAsync();

                var actionPlanData = await _schedulerActionPlanRepository.Get().Where(ap => ap.SchedulerPlanId == item.Id).Include(o => o.SchedulerAction).Include(o => o.SchedulerPlan).AsNoTracking().ToListAsync();
                var scheduler = await _scheduler.GetScheduler();
                foreach (var ap in actionPlanData.AsParallel())
                {
                    Execute.RemoveJob(scheduler, ap.SchedulerAction.ActionName, ap.Id);

                    var plan = ap.SchedulerPlan;
                    var action = ap.SchedulerAction;
                    Execute.AddJob(scheduler, new Application.Scheduler.Models.SchedulerPlan
                    {
                        DailyEveryEndingAtTime = plan.DailyEveryEndingAtTime,
                        DailyEveryStartingAtTime = plan.DailyEveryStartingAtTime,
                        DailyEveryTime = plan.DailyEveryTime,
                        DailyEveryType = plan.DailyEveryType,
                        DailyFrequenceType = plan.DailyFrequenceType,
                        DailyOnceTime = plan.DailyOnceTime,
                        DayOfMonth = plan.DayOfMonth,
                        EndDate = plan.EndDate,
                        Frequency = plan.Frequency,
                        Id = plan.Id,
                        IsActive = plan.IsActive,
                        OneTimeOccurrenceTime = plan.OneTimeOccurrenceTime,
                        RecursEvery = plan.RecursEvery,
                        RowId = plan.RowId,
                        RowVersion = plan.RowVersion,
                        StartDate = plan.StartDate,
                        Title = plan.Title,
                        Type = plan.Type,
                        Weekdays = plan.Weekdays
                    },
                        new Application.Scheduler.Models.SchedulerAction
                        {
                            ActionName = action.ActionName,
                            ActionType = action.ActionType,
                            BaseUrl = action.BaseUrl,
                            Id = action.Id,
                            IsActive = action.IsActive,
                            IsSystemic = action.IsSystemic,
                            QueryString = action.QueryString,
                            RowId = action.RowId,
                            RowVersion = action.RowVersion,
                            UserId = action.UserId
                        },
                        new Application.Scheduler.Models.SchedulerActionPlan
                        {
                            Id = ap.Id,
                            LastRun = ap.LastRun,
                            RowId = ap.RowId,
                            RowVersion = ap.RowVersion,
                            SchedulerActionId = ap.SchedulerActionId,
                            SchedulerPlanId = ap.SchedulerPlanId
                        });
                }
            }
            catch (Exception)
            {
                throw;
            }
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
