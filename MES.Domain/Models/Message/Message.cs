using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Message
{
    [Index(nameof(RowId), IsUnique = true)]
    public class Message
    {
        [Key]
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Message**Content")]
        public string MessageContent { get; set; }

        [Display(Name = "Message**File")]
        [StringLength(64)]
        public string MessageFile { get; set; }

        [ForeignKey(nameof(MessageRoom))]
        public long MessageRoomId { get; set; }
        public MessageRoom MessageRoom { get; set; }

        [ForeignKey(nameof(ReplyMessage))]
        public long? ReplyMessageId { get; set; }
        public Message ReplyMessage { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string SenderId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public ICollection<MessageRecipient> MessageRecipients_MessageId { get; set; }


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
