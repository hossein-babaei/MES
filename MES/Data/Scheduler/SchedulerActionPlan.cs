using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Data.Scheduler
{
    public class SchedulerActionPlan
    {
        [Key]
        public long Id { get; set; }

        public DateTime? LastRun { get; set; }

        public long SchdulerActionId { get; set; }
        public SchedulerAction SchedulerAction { get; set; }

        public long SchdulerPlanId { get; set; }
        public SchedulerPlan SchedulerPlan { get; set; }
    }
}
