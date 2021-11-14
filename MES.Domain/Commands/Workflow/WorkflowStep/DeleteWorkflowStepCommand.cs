namespace MES.Domain.Commands.Workflow.WorkflowStep
{
    public class DeleteWorkflowStepCommand : WorkflowStepCommand
    {
        public DeleteWorkflowStepCommand()
        {

        }

        public DeleteWorkflowStepCommand(long id)
        {
            Id = id;
        }
    }
}
