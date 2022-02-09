using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SupportTicketingSupporterAccess
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SupportTicketingSupporterAccess**ValidFrom")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SupportTicketingSupporterAccess**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [Display(Name = "SupportTicketingSupporterAccess**SupporterId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SupportTicketingSupporter))]
        public long SupporterId { get; set; }
        public SupportTicketingSupporter SupportTicketingSupporter { get; set; }

        [Display(Name = "SupportTicketingSupporterAccess**SubModuleId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemSubModule))]
        public long SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        [Display(Name = "SupportTicketingSupporterAccess**FunctionId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemFunction))]
        public long FunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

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
