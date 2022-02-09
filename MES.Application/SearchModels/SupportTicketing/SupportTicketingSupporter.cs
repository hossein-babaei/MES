using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SupportTicketingSupporter
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SupportTicketingSupporter**NickName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NickName { get; set; }
        
        [Display(Name = "SupportTicketingSupporter**ValidFrom")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SupportTicketingSupporter**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public ICollection<SupportTicketingRoom> SupportTicketingRooms_SupporterId { get; set; }

        public ICollection<SupportTicketingSupporterAccess> SupportTicketingSupporterAccesses_SupporterId { get; set; }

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
