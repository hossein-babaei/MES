using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowMessage.Custom
{
    public class SaveReplyCommand : Command
    {
        public string UserId { get; set; }
        public long MessageId { get; set; }
        public long WorkflowStepId { get; set; }
        public string Subject { get; set; }
        public string ReceiverId { get; set; }
        public string MessageContent { get; set; }
        public string Attachments { get; set; }

        //public SaveReplyCommand(string userId, long messageId, long workflowStepId, string subject, string receiverId, string note, string attachments)
        //{
        //    UserId = userId;
        //    MessageId = messageId;
        //    WorkflowStepId = workflowStepId;
        //    Subject = subject;
        //    ReceiverId = receiverId;
        //    Note = note;
        //    Attachments = attachments;
        //}
    }
}
