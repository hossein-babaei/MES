using System;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowRecipientSearchModel
    {
        public long Id { get; set; }
        public bool IsRead { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public DateTime? ReminderDateTime { get; set; }
        public DateTime? ReadDateTime { get; set; }
        public string ReceiverUserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
        public long? CategoryId { get; set; }
        public WorkflowMessageCategorySearchModel MessageCategory { get; set; }
        public long MessageId { get; set; }
        public WorkflowMessageSearchModel WorkflowMessage { get; set; }
    }
}
