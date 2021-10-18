using System;

namespace MES.Application.ViewModels.Workflow
{
    public class WorkflowRecipientViewModel
    {
        public long Id { get; set; }
        public bool IsRead { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public DateTime? ReminderDateTime { get; set; }
        public DateTime? ReadDateTime { get; set; }
        public string ReceiverUserId { get; set; }
        public long MessageId { get; set; }
        public long? CategoryId { get; set; }
        public string RowId { get; set; }
    }
}
