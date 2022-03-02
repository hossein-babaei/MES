using System;

namespace MES.Domain.Commands.Message.MessageRecipient
{
    public class CreateMessageRecipientCommand : MessageRecipientCommand
    {
        public CreateMessageRecipientCommand()
        {

        }

        public CreateMessageRecipientCommand(bool isRead, DateTime? readDateTime, long messageId, string userId)
        {
            IsRead = isRead;
            ReadDateTime = readDateTime;
            MessageId = messageId;
            UserId = userId;
        }
    }
}
