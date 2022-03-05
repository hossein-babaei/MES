using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Scheduler.SchedulerPlan
{
    public class SchedulerPlanCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SchedulerPlanTypes Type { get; set; }
        public SchedulerPlanFrequency Frequency { get; set; }
        public int RecursEvery { get; set; }
        public DateTime? OneTimeOccurrenceTime { get; set; }
        public string Weekdays { get; set; }
        public int DayOfMonth { get; set; } // day {DayOfMonth} of every {RecursEvery} month(s)
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; }
        public int DailyOnceTime { get; set; } //h * 60 + m
        public int DailyEveryTime { get; set; }
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; }
        public int DailyEveryStartingAtTime { get; set; } //h * 60 + m
        public int DailyEveryEndingAtTime { get; set; } //h * 60 + m
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
