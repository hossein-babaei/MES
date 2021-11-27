using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowMessage
{
    public class WorkflowMessageCommand : Command
    {
        public long Id { get; set; }
        public string Attachment { get; set; }
        public string Title { get; set; }
        public string MessageCommand { get; set; }
        public bool IsDone { get; set; } = false;
        public WorkflowMessageType Type { get; set; }
        public string TreeId { get; set; }
        public long? RelatedMessageId { get; set; }
        public long WorkflowStepId { get; set; }
    }
}
