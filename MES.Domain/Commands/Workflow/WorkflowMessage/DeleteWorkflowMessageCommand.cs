using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowMessage
{
    public class DeleteWorkflowMessageCommand : WorkflowMessageCommand
    {
        public DeleteWorkflowMessageCommand()
        {

        }

        public DeleteWorkflowMessageCommand(long id)
        {
            Id = id;
        }
    }
}
