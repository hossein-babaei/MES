using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingMessage
{
    public class SupportTicketingMessageCommand : Command
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Content { get; set; }
        public string Attachment { get; set; }
        public string AttachmentName { get; set; }
        public long SupportTicketingRoomId { get; set; }
        public string SenderId { get; set; }
    }
}
