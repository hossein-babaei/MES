namespace MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate
{
    public class DeleteWorkflowProcessTemplateCommand : WorkflowProcessTemplateCommand
    {
        public DeleteWorkflowProcessTemplateCommand()
        {

        }

        public DeleteWorkflowProcessTemplateCommand(long id)
        {
            Id = id;
        }
    }
}
