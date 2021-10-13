using MES.Application.Library.Enums;

namespace MES.Domain.Commands.Workflow.WorkflowMessage
{
    public class CreateWorkflowMessageCommand : WorkflowMessageCommand
    {
        public CreateWorkflowMessageCommand()
        {

        }

        public CreateWorkflowMessageCommand(string title, string note, bool isDone, WorkflowMessageType type, long? relatedMessageId, long workflowStepId)
        {
            Id = 0;
            Title = title;
            Note = note;
            IsDone = isDone;
            Type = type;
            RelatedMessageId = relatedMessageId;
            WorkflowStepId = workflowStepId;
        }
    }
}
