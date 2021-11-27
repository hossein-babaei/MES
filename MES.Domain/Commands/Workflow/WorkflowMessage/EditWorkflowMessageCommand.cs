using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowMessage
{
    public class EditWorkflowMessageCommand : WorkflowMessageCommand
    {
        public EditWorkflowMessageCommand()
        {

        }

        public EditWorkflowMessageCommand(long id, string title, string messageCommand, bool isDone, WorkflowMessageType type, string treeId, long? relatedMessageId, long workflowStepId)
        {
            Id = id;
            Title = title;
            MessageCommand = messageCommand;
            IsDone = isDone;
            Type = type;
            TreeId = treeId;
            RelatedMessageId = relatedMessageId;
            WorkflowStepId = workflowStepId;
        }
    }
}
