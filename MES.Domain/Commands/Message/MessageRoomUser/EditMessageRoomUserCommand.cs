using System;

namespace MES.Domain.Commands.Message.MessageRoomUser
{
    public class EditMessageRoomUserCommand : MessageRoomUserCommand
    {
        public EditMessageRoomUserCommand()
        {

        }

        public EditMessageRoomUserCommand(long id, DateTime validFrom, DateTime? validTo, long messageRoomId, string userId)
        {
            Id = id;
            ValidFrom = validFrom;
            ValidTo = validTo;
            MessageRoomId = messageRoomId;
            UserId = userId;
        }
    }
}
