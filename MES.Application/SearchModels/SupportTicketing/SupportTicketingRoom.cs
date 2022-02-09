using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    [Index(nameof(TicketCode))]
    public class SupportTicketingRoom
    {
        [Key]
        public long Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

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
        [EnumDataType(typeof(SupportTicketingStatus))]
        public SupportTicketingStatus Status { get; set; } = SupportTicketingStatus.Open;

        [Required]
        [StringLength(450)]
        public string StartedByUserId { get; set; }

        [StringLength(450)]
        public string EndedByUserId { get; set; }

        [Required]
        [ForeignKey(nameof(Supporter))]
        public long SupporterId { get; set; }
        public SupportTicketingSupporter Supporter { get; set; }

        [Display(Name = "SupportTicketingRoom**SupportTicketingTypeId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SupportTicketingType))]
        public long SupportTicketingTypeId { get; set; }
        public SupportTicketingType SupportTicketingType { get; set; }

        [Required]
        [ForeignKey(nameof(SystemSubModule))]
        public long SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        [Required]
        [ForeignKey(nameof(SystemFunction))]
        public long FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }


        public ICollection<SupportTicketingMessage> SupportTicketingMessages_SupportTicketingRoomId { get; set; }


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
