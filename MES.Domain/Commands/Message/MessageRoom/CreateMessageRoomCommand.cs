using System;

namespace MES.Domain.Commands.Message.MessageRoom
{
    public class CreateMessageRoomCommand : MessageRoomCommand
    {
        public CreateMessageRoomCommand()
        {

        }

        public CreateMessageRoomCommand(DateTime createdAt, DateTime updatedAt, string startedByUserId, long? groupId)
        {
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            StartedByUserId = startedByUserId;
            GroupId = groupId;
        }
    }
}
