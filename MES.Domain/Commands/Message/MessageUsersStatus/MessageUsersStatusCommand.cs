using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Message.MessageUsersStatus
{
    public class MessageUsersStatusCommand : Command
    {
        public long Id { get; set; }
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }
        public string ConnectionId { get; set; }
        public string UserId { get; set; }
    }
}
