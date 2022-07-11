using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    public class SystemReportParameter
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemReportParameter**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SystemReportParameter**ParameterType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportParameterType ParameterType { get; set; }

        public long? SystemReportListParameterId { get; set; }
        public SystemReportListParameterDetail SystemReportListParameter { get; set; }

        public ICollection<SystemReportDataParameter> ReportDataParameters_SystemReportParameterId { get; set; }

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
