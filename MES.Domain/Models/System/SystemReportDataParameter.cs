using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    public class SystemReportDataParameter
    {
        [Key]
        public long Id { get; set; }

        public int Sequence { get; set; }

        [Required]
        public long SystemReportId { get; set; }
        public SystemReport SystemReport { get; set; }

        [Required]
        public long SystemReportParameterId { get; set; }
        public SystemReportParameter SystemReportParameter { get; set; }

        [Display(Name = "SystemReportDataParameter**ColumnFilter")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string FilterColumn { get; set; }

        [Display(Name = "SystemReportDataParameter**ColumnFilter")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64)]
        public string FilterColumnType { get; set; }

        [Display(Name = "SystemReportDataParameter**FilterOperator")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(8)]
        public ReportFilterOperator FilterOperator { get; set; }

        [Display(Name = "SystemReportDataParameter**DefaultValue")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string DefaultValue { get; set; }

        [Display(Name = "SystemReportDataParameter**LookupPlaceholder")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string LookupPlaceholder { get; set; }

        [Display(Name = "SystemReportDataParameter**SystemicValueVisibility")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool SystemicValueVisibility { get; set; }

        [Display(Name = "SystemReportDataParameter**Row")]
        public int? Row { get; set; }

        [Display(Name = "SystemReportDataParameter**Column")]
        public int? Column { get; set; }

        [ForeignKey(nameof(SystemicValue))]
        public long? SystemicValueId { get; set; }
        public SystemReportDataParameterSystemicValue SystemicValue { get; set; }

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
