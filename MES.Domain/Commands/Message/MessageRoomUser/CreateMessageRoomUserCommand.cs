using System;

namespace MES.Domain.Commands.Message.MessageRoomUser
{
    public class CreateMessageRoomUserCommand : MessageRoomUserCommand
    {
        public CreateMessageRoomUserCommand()
        {

        }

        public CreateMessageRoomUserCommand(DateTime validFrom, DateTime? validTo, long messageRoomId, string userId)
        {
            ValidFrom = validFrom;
            ValidTo = validTo;
            MessageRoomId = messageRoomId;
            UserId = userId;
        }
    }
}
