using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Message
{
    [Index(nameof(RowId))]
    public class MessageUsersStatus
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "MessageUsersStatus**IsOnline")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsOnline { get; set; }

        [Display(Name = "MessageUsersStatus**LastSeen")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime LastSeen { get; set; }

        [Display(Name = "MessageUsersStatus**ConnectionId")]
        public string ConnectionId { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
