using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Scheduler.SchedulerPlan.Custom
{
    public class CreateSchedulerPlanCustomCommand : Command
    {
        public string Title { get; set; }
        public SchedulerPlanTypes Type { get; set; } = SchedulerPlanTypes.OneTime;
        public SchedulerPlanFrequency Frequency { get; set; } = SchedulerPlanFrequency.Daily;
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
    }
}
