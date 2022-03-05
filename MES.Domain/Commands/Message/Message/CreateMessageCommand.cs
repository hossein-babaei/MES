using System;

namespace MES.Domain.Commands.Message.Message
{
    public class CreateMessageCommand : MessageCommand
    {
        public CreateMessageCommand()
        {

        }

        public CreateMessageCommand(DateTime createdAt, string messageContent, string messageFile, long messageRoomId, long? replyMessageId, string senderId)
        {
            CreatedAt = createdAt;
            MessageContent = messageContent;
            MessageFile = messageFile;
            MessageRoomId = messageRoomId;
            ReplyMessageId = replyMessageId;
            SenderId = senderId;
        }
    }
}
