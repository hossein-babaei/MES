namespace MES.Domain.Commands.Scheduler.SchedulerAction
{
    public class DeleteSchedulerActionCommand : SchedulerActionCommand
    {
        public DeleteSchedulerActionCommand()
        {

        }

        public DeleteSchedulerActionCommand(long id)
        {
            Id = id;
        }
    }
}
