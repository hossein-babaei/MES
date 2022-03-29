using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System.Collections.Generic;

namespace MES.Domain.Commands.Scheduler.SchedulerPlan.Custom
{
    public class EditSchedulerPlanCustomCommand : Command
    {
        public string RowId { get; set; }
        public string Title { get; set; }
        public SchedulerPlanTypes Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;
        public SchedulerPlanFrequency Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;
        public string OneTimeOccurrenceDate { get; set; }
        public string OneTimeOccurrenceTime { get; set; }
        public int RecursEvery { get; set; }
        public string Weekdays { get; set; }
        public int DayOfMonth { get; set; }
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; } = SchedulerPlanDailyFrequence.OccursOnce;
        public string DailyOnceTime { get; set; }
        public int DailyEveryTime { get; set; }
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; } = SchedulerPlanDailyEveryTimeTypes.Hours;
        public string DailyEveryStartingAtTime { get; set; }
        public string DailyEveryEndingAtTime { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool IsActive { get; set; }
        public string SelectedActionIds { get; set; }
        public List<SchedulerActions> SchedulerActions { get; set; }
    }

    public class SchedulerActions
    {
        public long Id { get; set; }
        public string BaseUrl { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemic { get; set; }
        public SchedulerActionTypes ActionType { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }
}
