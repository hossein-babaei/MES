using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Scheduler.SchedulerActionPlan
{
    public class SchedulerActionPlanCommand : Command
    {
        public long Id { get; set; }
        public DateTime? LastRun { get; set; }
        public long SchedulerActionId { get; set; }
        public long SchedulerPlanId { get; set; }
    }
}
