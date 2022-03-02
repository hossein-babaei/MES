using System;

namespace MES.Domain.Commands.Message.MessageRecipient
{
    public class EditMessageRecipientCommand : MessageRecipientCommand
    {
        public EditMessageRecipientCommand()
        {

        }

        public EditMessageRecipientCommand(long id, bool isRead, DateTime? readDateTime, long messageId, string userId)
        {
            Id = id;
            IsRead = isRead;
            ReadDateTime = readDateTime;
            MessageId = messageId;
            UserId = userId;
        }
    }
}
