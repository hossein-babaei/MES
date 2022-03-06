using System;

namespace MES.Application.ViewModels.Scheduler
{
    public class SchedulerActionPlanViewModel
    {
        public long Id { get; set; }
        public DateTime? LastRun { get; set; }
        public long SchedulerActionId { get; set; }
        public long SchedulerPlanId { get; set; }
        public string RowId { get; set; }
    }
}
