using System;

namespace MES.Domain.Commands.Message.MessageRoom
{
    public class EditMessageRoomCommand : MessageRoomCommand
    {
        public EditMessageRoomCommand()
        {

        }

        public EditMessageRoomCommand(long id, DateTime createdAt, DateTime updatedAt, string startedByUserId, long? groupId)
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            StartedByUserId = startedByUserId;
            GroupId = groupId;
        }
    }
}
