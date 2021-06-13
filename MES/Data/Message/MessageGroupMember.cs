using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Data.Message
{
    public class MessageGroupMember
    {
        [Key]
        public long Id { get; set; }

        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        [StringLength(450)]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        public long MessageGroupId { get; set; }
        public MessageGroup MessageGroup { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
