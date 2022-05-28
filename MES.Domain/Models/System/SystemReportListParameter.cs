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

        [Display(Name = "SystemReportListParameter**ListKey")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListKey { get; set; }

        [Display(Name = "SystemReportListParameter**ListValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListValue { get; set; }

        public ICollection<SystemReportParameter> SystemReportParameters { get; set; }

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
