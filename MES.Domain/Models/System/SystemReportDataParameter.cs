using MES.Application.Library.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    public class SystemReportDataParameter
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long SystemReportId { get; set; }
        public SystemReport SystemReport { get; set; }

        [Required]
        public long SystemReportParameterId { get; set; }
        public SystemReportParameter SystemReportParameter { get; set; }

        [Display(Name = "SystemReportDataParameter**DefaultValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string DefaultValue { get; set; }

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
