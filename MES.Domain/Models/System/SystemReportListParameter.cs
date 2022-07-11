using MES.Application.Library.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    public class SystemReportListParameter
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemReportListParameter**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        public ICollection<SystemReportListParameterDetail> SystemReportListParameterDetails_ReportListParameterId { get; set; }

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
