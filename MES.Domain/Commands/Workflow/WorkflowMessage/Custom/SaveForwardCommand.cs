using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowMessage.Custom
{
    public class SaveForwardCommand : Command
    {
        public string UserId { get; set; }
        public long MessageId { get; set; }
        public long WorkflowStepId { get; set; }
        public string Subject { get; set; }
        public string Receivers { get; set; }
        public string MessageContent { get; set; }
        public string Attachments { get; set; }
    }
}
