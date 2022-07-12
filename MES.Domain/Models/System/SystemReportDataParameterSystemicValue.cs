using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    public class SystemReportDataParameterSystemicValue
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemReportDataParameterSystemicValue**ValueTitle")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ValueTitle { get; set; }

        [Display(Name = "SystemReportDataParameterSystemicValue**ValueType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportParameterType ValueType { get; set; }

        public ICollection<SystemReportDataParameter> SystemReportDataParameters { get; set; }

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
