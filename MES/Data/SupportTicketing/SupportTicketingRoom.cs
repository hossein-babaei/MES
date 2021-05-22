using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Data
{
    [Index(nameof(RowId))]
    [Index(nameof(TicketCode))]
    public class SupportTicketingRoom
    {
        [Key]
        public long Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [Required]
        [StringLength(450)]
        public string StartedByUserId { get; set; }

        [Required]
        [StringLength(450)]
        public string SupporterUserId { get; set; }

        [Display(Name = "SupportTicketingRoom**TicketCode")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(16)]
        public string TicketCode { get; set; }

        [Display(Name = "SupportTicketingRoom**Subject")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Subject { get; set; }

        [Display(Name = "SupportTicketingRoom**Status")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Status { get; set; } = (byte)SupportTicketingStatus.Open;

        [Display(Name = "SupportTicketingRoom**SupportTicketingTypeId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SupportTicketingTypeId { get; set; }
        public SupportTicketingType SupportTicketingType { get; set; }

        [Required]
        public long SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        [Required]
        public long FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }


        public ICollection<SupportTicketingMessage> SupportTicketingMessages { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
