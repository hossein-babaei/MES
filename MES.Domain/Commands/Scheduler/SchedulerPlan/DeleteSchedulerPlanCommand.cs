namespace MES.Domain.Commands.Scheduler.SchedulerPlan
{
    public class DeleteSchedulerPlanCommand : SchedulerPlanCommand
    {
        public DeleteSchedulerPlanCommand()
        {

        }

        public DeleteSchedulerPlanCommand(long id)
        {
            Id = id;
        }
    }
}
