using MES.Application.Library.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    public class SystemReportListParameterDetail
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemReportListParameterDetail**ListKey")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListKey { get; set; }

        [Display(Name = "SystemReportListParameterDetail**ListValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListValue { get; set; }

        [ForeignKey(nameof(SystemReportListParameter))]
        [Display(Name = "SystemReportListParameterDetail**ReportListParameterId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long ReportListParameterId { get; set; }
        public SystemReportListParameter SystemReportListParameter { get; set; }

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
