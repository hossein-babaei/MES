using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SupportTicketingMessageSearchModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Content { get; set; }
        public string Attachment { get; set; }
        public string AttachmentName { get; set; }

        [ForeignKey(nameof(SupportTicketingRoom))]
        public long SupportTicketingRoomId { get; set; }
        public SupportTicketingRoomSearchModel SupportTicketingRoom { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string SenderId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}
