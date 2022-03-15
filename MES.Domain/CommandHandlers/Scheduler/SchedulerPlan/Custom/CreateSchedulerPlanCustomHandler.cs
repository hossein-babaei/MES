using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Scheduler.SchedulerPlan.Custom;
using MES.Domain.Interfaces.Scheduler;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerPlan.Custom
{
    public class CreateSchedulerPlanCustomHandler : IRequestHandler<CreateSchedulerPlanCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerPlanRepository _repository;

        public CreateSchedulerPlanCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISchedulerPlanRepository repository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSchedulerPlanCustomCommand request, CancellationToken cancellationToken)
        {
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

                _repository.Add(new Models.Scheduler.SchedulerPlan
                {
                    Title = request.Title,
                    Type = request.Type,
                    OneTimeOccurrenceTime = d,
                    StartDate = d,
                    IsActive = request.IsActive
                });
            }
            else
            {
                if (request.RecursEvery < 1)
                {
                    _notifier.RaiseError("Error", ErrorMessage.RecursStepMustBeAPositiveNumberAndGreaterThanZero);
                    return await Task.FromResult(_notifier.GetAll());
                }

                var plan = new Models.Scheduler.SchedulerPlan
                {
                    IsActive = request.IsActive,
                    Title = request.Title,
                    Type = request.Type,
                    Frequency = request.Frequency,
                    RecursEvery = request.RecursEvery,
                    DailyFrequenceType = request.DailyFrequenceType,
                    Weekdays = request.Frequency.Equals((byte)SchedulerPlanFrequency.Weekly) ? request.Weekdays : null
                };

                if (request.DailyFrequenceType.Equals((byte)SchedulerPlanDailyFrequence.OccursEvery))
                {
                    if (request.DailyEveryTime < 1)
                    {
                        _notifier.RaiseError("Error", ErrorMessage.TheDailyOccursTimeMustBeAPositiveNumberAndGreaterThanZero);
                        return await Task.FromResult(_notifier.GetAll());
                    }

                    if (request.Frequency.Equals((byte)SchedulerPlanFrequency.Monthly))
                    {
                        if (request.DayOfMonth < 1 && request.DayOfMonth > 12)
                        {
                            _notifier.RaiseError("Error", ErrorMessage.TheDayOfTheMonthMustBeBetweenOneAndTwelve);
                            return await Task.FromResult(_notifier.GetAll());
                        }
                        else
                            plan.DayOfMonth = request.DayOfMonth;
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

                    plan.DailyEveryType = request.DailyEveryType;
                    plan.DailyEveryTime = request.DailyEveryTime;
                    plan.Frequency = request.Frequency;
                    plan.DailyEveryStartingAtTime = (startAtDateTime.Hour * 60) + startAtDateTime.Minute;
                    plan.DailyEveryEndingAtTime = (endAtDateTime.Hour * 60) + endAtDateTime.Minute;
                }
                else
                {
                    var dailyOnce = request.DailyOnceTime.Split(':');

                    plan.DailyOnceTime = (Convert.ToInt32(dailyOnce[0]) * 60) + Convert.ToInt32(dailyOnce[1]);
                }

                var startDate = request.StartDate.Split('/');
                plan.StartDate = new DateTime(Convert.ToInt32(startDate[0]), Convert.ToInt32(startDate[1]), Convert.ToInt32(startDate[2]), CultureInfo.CurrentCulture.Calendar);

                if (!string.IsNullOrEmpty(request.EndDate))
                {
                    var endDate = request.EndDate.Split('/');
                    plan.EndDate = new DateTime(Convert.ToInt32(endDate[0]), Convert.ToInt32(endDate[1]), Convert.ToInt32(endDate[2]), CultureInfo.CurrentCulture.Calendar);
                    if (plan.EndDate.Value < plan.StartDate)
                    {
                        _notifier.RaiseError("Error", ErrorMessage.TheStartDateMustBeSmallerThanEndDate);
                        return await Task.FromResult(_notifier.GetAll());
                    }
                }

                _repository.Add(plan);
            }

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
