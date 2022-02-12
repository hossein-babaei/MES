using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.Scheduler
{
    public class SchedulerActionPlanSearchModel
    {
        public long Id { get; set; }
        public DateTime? LastRun { get; set; }

        [ForeignKey(nameof(SchedulerAction))]
        public long SchedulerActionId { get; set; }
        public SchedulerActionSearchModel SchedulerAction { get; set; }

        [ForeignKey(nameof(SchedulerPlan))]
        public long SchedulerPlanId { get; set; }
        public SchedulerPlanSearchModel SchedulerPlan { get; set; }
    }
}
