using System;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient
{
    public class CreateWorkflowRecipientCommand : WorkflowRecipientCommand
    {
        public CreateWorkflowRecipientCommand()
        {

        }

        public CreateWorkflowRecipientCommand(bool isRead, bool isDeleted, DateTime? reminderDateTime, string receiverUserId, long? categoryId)
        {
            Id = 0;
            IsRead = isRead;
            IsDeleted = isDeleted;
            ReminderDateTime = reminderDateTime;
            ReceiverUserId = receiverUserId;
            CategoryId = categoryId;
        }
    }
}
