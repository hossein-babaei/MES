using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.Workflow.WorkflowMessage.Custom
{
    public class SaveReplyCommand : Command
    {
        public string UserId { get; set; }
        public string RowId { get; set; }
        public string Subject { get; set; }
        public string ReceiverId { get; set; }
        public string Note { get; set; }

        public SaveReplyCommand(string userId, string rowId, string subject, string receiverId, string note)
        {
            UserId = userId;
            RowId = rowId;
            Subject = subject;
            ReceiverId = receiverId;
            Note = note;
        }
    }
}
