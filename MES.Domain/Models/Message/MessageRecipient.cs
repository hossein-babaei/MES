using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Message
{
    [Index(nameof(RowId), IsUnique = true)]
    public class MessageRecipient
    {
        [Key]
        public long Id { get; set; }

        public bool IsRead { get; set; }

        public DateTime? ReadDateTime { get; set; }

        [ForeignKey(nameof(Message))]
        public long MessageId { get; set; }
        public Message Message { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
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
