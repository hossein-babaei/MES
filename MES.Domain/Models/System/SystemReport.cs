using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    public class SystemReport
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemReport**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SystemReport**ReportType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportType ReportType { get; set; }

        [Display(Name = "SystemReport**ReportDataType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportDataType ReportDataType { get; set; }

        [Display(Name = "SystemReport**MaximumParameterDisplayColumn")]
        public int? MaximumParameterDisplayColumn { get; set; }

        [Required]
        [ForeignKey(nameof(SystemReportConnection))]
        public long SystemReportConnectionId { get; set; }
        public SystemReportConnection SystemReportConnection { get; set; }

        [ForeignKey(nameof(SystemReportQueryData))]
        public long? SystemReportQueryDataId { get; set; }
        public SystemReportQueryData SystemReportQueryData { get; set; }

        [Required]
        [ForeignKey(nameof(SystemFunction))]
        public long SystemFunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }

        public string StoredProcedureName { get; set; }

        public ICollection<SystemReportDataParameter> SystemReportDataParameters_SystemReportId { get; set; }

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
