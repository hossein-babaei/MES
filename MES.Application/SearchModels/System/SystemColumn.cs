using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemColumn
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemColumn**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemColumn**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; }

        [Display(Name = "SystemColumn**IsDbRequired")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsDbRequired { get; set; }

        [Display(Name = "SystemColumn**Length")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Length { get; set; }

        [Display(Name = "SystemColumn**SystemFunction")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemFunction))]
        public long SystemFunctionId { get; set; }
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
