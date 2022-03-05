namespace MES.Domain.Commands.Scheduler.SchedulerActionPlan
{
    public class DeleteSchedulerActionPlanCommand : SchedulerActionPlanCommand
    {
        public DeleteSchedulerActionPlanCommand()
        {

        }

        public DeleteSchedulerActionPlanCommand(long id)
        {
            Id = id;
        }
    }
}
