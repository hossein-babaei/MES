using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Message.MessageGroup
{
    public class MessageGroupCommand : Command
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Title { get; set; }
        public MessageGroupTypes Type { get; set; }
        public string Avatar { get; set; }
        public string OwnerUserId { get; set; }
        public long MessageRoomId { get; set; }
    }
}
