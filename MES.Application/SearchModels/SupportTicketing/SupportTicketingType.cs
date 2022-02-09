using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SupportTicketingType
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SupportTicketingType**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SupportTicketingType**DefaultMessage")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string DefaultMessage { get; set; }

        [Display(Name = "SupportTicketingType**CloseTicketAfterHours")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int CloseTicketAfterHours { get; set; }

        [Display(Name = "SupportTicketingType**ValidFrom")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SupportTicketingType**ValidTo")]
        public DateTime? ValidTo { get; set; }

        public ICollection<SupportTicketingRoom> SupportTicketingRooms_SupportTicketingTypeId { get; set; }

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
