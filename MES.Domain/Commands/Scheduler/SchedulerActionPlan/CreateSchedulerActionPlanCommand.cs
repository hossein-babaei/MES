using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Domain.Commands.Scheduler.SchedulerActionPlan
{
    public class CreateSchedulerActionPlanCommand : SchedulerActionPlanCommand
    {
        public CreateSchedulerActionPlanCommand()
        {

        }

        public CreateSchedulerActionPlanCommand(DateTime? lastRun, long schedulerActionId, long schedulerPlanId)
        {
            LastRun = lastRun;
            SchedulerActionId = schedulerActionId;
            SchedulerPlanId = schedulerActionId;
        }
    }
}
