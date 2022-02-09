using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SupportTicketingMessage
    {
        [Key]
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "SupportTicketing**Content")]
        public string Content { get; set; }

        [Display(Name = "SupportTicketing**Attachment")]
        [StringLength(64)]
        public string Attachment { get; set; }

        [Display(Name = "SupportTicketing**AttachmentName")]
        public string AttachmentName { get; set; }

        [Required]
        [ForeignKey(nameof(SupportTicketingRoom))]
        public long SupportTicketingRoomId { get; set; }
        public SupportTicketingRoom SupportTicketingRoom { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string SenderId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }


        [Required]
        [IgnoreProperty]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [IgnoreProperty]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
