using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Message.MessageRoomUser
{
    public class MessageRoomUserCommand : Command
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }
        public long MessageRoomId { get; set; }
        public string UserId { get; set; }
    }
}
