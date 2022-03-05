using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Message.MessageRoom
{
    public class MessageRoomCommand : Command
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string StartedByUserId { get; set; }
        public long? GroupId { get; set; }
    }
}
