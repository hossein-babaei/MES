using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Data.Message
{
    public class MessageRoom
    {
        [Key]
        public long Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [Required]
        [StringLength(450)]
        public string StartedByUserId { get; set; }

        public ICollection<Message> Messages { get; set; }
        public ICollection<MessageRoomUser> MessageRoomUsers { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
