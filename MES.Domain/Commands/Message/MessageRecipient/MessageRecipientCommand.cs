using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.Message.MessageRecipient
{
    public class MessageRecipientCommand : Command
    {
        public long Id { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadDateTime { get; set; }
        public long MessageId { get; set; }
        public string UserId { get; set; }
    }
}
