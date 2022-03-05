using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.Scheduler.SchedulerPlan
{
    public class EditSchedulerPlanCommand : SchedulerPlanCommand
    {
        public EditSchedulerPlanCommand()
        {

        }

        public EditSchedulerPlanCommand(
            long id,
            string title,
            SchedulerPlanTypes type,
            SchedulerPlanFrequency frequency,
            int recursEvery,
            DateTime? oneTimeOccuranceTime,
            string weekdays, 
            int dayOfMonth, 
            SchedulerPlanDailyFrequence dailyFrequenceType, 
            int dailyOnceTime,
            int dailyEveryTime, 
            SchedulerPlanDailyEveryTimeTypes dailyEveryType,
            int dailyEveryStartingAtTime,
            int dailyEveryEndingAtTime,
            DateTime startDate, 
            DateTime? endDate, 
            bool isActive)
        {
            Id = id;
            Title = title;
            Type = type;
            Frequency = frequency;
            RecursEvery = recursEvery;
            OneTimeOccurrenceTime = oneTimeOccuranceTime;
            Weekdays = weekdays;
            DayOfMonth = dayOfMonth;
            DailyFrequenceType = dailyFrequenceType;
            DailyOnceTime = dailyOnceTime;
            DailyEveryTime = dailyEveryTime;
            DailyEveryType = dailyEveryType;
            DailyEveryStartingAtTime = dailyEveryStartingAtTime;
            DailyEveryEndingAtTime = dailyEveryEndingAtTime;
            StartDate = startDate;
            EndDate = endDate;
            IsActive = isActive;
        }
    }
}
