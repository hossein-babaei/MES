using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient
{
    public class WorkflowRecipientCommand : Command
    {
        public long Id { get; set; }
        public bool IsRead { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ReminderDateTime { get; set; }
        public DateTime? ReadDateTime { get; set; }
        public string ReceiverUserId { get; set; }
        public long MessageId { get; set; }
        public long? CategoryId { get; set; }
    }
}
