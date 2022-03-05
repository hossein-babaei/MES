using System;

namespace MES.Domain.Commands.Scheduler.SchedulerActionPlan
{
    public class EditSchedulerActionPlanCommand : SchedulerActionPlanCommand
    {
        public EditSchedulerActionPlanCommand()
        {

        }

        public EditSchedulerActionPlanCommand(long id, DateTime? lastRun, long schedulerActionId, long schedulerPlanId)
        {
            Id = id;
            LastRun = lastRun;
            SchedulerActionId = schedulerActionId;
            SchedulerPlanId = schedulerActionId;
        }
    }
}
