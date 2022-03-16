using System;
using System.Collections.Generic;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingMessageViewModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Content { get; set; }
        public string Attachment { get; set; }
        public string AttachmentName { get; set; }
        public long SupportTicketingRoomId { get; set; }
        public string SenderId { get; set; }
        public string RowId { get; set; }
    }
}
