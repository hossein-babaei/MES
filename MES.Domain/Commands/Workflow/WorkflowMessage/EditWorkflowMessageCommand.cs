using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowMessage
{
    public class EditWorkflowMessageCommand : WorkflowMessageCommand
    {
        public EditWorkflowMessageCommand()
        {

        }

        public EditWorkflowMessageCommand(long id, string title, string note, bool isDone, WorkflowMessageType type, long? relatedMessageId, long workflowStepId)
        {
            Id = id;
            Title = title;
            Note = note;
            IsDone = isDone;
            Type = type;
            RelatedMessageId = relatedMessageId;
            WorkflowStepId = workflowStepId;
        }
    }
}
