using System;

namespace MES.Domain.Commands.Message.Message
{
    public class EditMessageCommand : MessageCommand
    {
        public EditMessageCommand()
        {

        }

        public EditMessageCommand(long id, DateTime createdAt, string messageContent, string messageFile, long messageRoomId, long? replyMessageId, string senderId)
        {
            Id = id;
            CreatedAt = createdAt;
            MessageContent = messageContent;
            MessageFile = messageFile;
            MessageRoomId = messageRoomId;
            ReplyMessageId = replyMessageId;
            SenderId = senderId;
        }
    }
}
