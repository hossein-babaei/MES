using System;

namespace MES.Domain.Commands.Workflow.WorkflowRecipient
{
    public class DeleteWorkflowRecipientCommand : WorkflowRecipientCommand
    {
        public DeleteWorkflowRecipientCommand()
        {

        }
        public DeleteWorkflowRecipientCommand(long id, bool isRead, bool isDeleted, DateTime? reminderDateTime, string receiverUserId, long? categoryId, long messageId)
        {
            Id = id;
            IsRead = isRead;
            IsDeleted = isDeleted;
            ReminderDateTime = reminderDateTime;
            ReceiverUserId = receiverUserId;
            CategoryId = categoryId;
            MessageId = messageId;
        }
    }
}
