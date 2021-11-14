namespace MES.Domain.Commands.Workflow.WorkflowTempInfo
{
    public class DeleteWorkflowTempInfoCommand : WorkflowTempInfoCommand
    {
        public DeleteWorkflowTempInfoCommand()
        {
                
        }

        public DeleteWorkflowTempInfoCommand(long id)
        {
            Id = id;
        }
    }
}
