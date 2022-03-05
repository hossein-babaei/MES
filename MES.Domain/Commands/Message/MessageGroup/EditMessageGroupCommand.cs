using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Commands.Message.MessageGroup
{
    public class EditMessageGroupCommand : MessageGroupCommand
    {
        public EditMessageGroupCommand()
        {

        }

        public EditMessageGroupCommand(long id, DateTime validFrom, DateTime? validTo, string title, MessageGroupTypes type, string avatar, string ownerUserId, long messageRoomId)
        {
            Id = id;
            ValidFrom = validFrom;
            ValidTo = validTo;
            Title = title;
            Type = type;
            Avatar = avatar;
            OwnerUserId = ownerUserId;
            MessageRoomId = messageRoomId;
        }
    }
}
