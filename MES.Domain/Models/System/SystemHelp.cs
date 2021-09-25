using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId))]
    public class SystemHelp
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemHelp**Content")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Content { get; set; }

        [Display(Name = "SystemHelp**ValidFrom")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SystemHelp**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemTranslate))]
        public long SystemTranslateId { get; set; }
        public SystemTranslate SystemTranslate { get; set; }

        [StringLength(450)]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        [StringLength(36)]
        [IgnoreProperty]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        [IgnoreProperty]
        public byte[] RowVersion { get; set; }
    }
}
