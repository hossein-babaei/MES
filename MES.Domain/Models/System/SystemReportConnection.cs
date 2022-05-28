using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    public class SystemReportConnection
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemReportConnection**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SystemReportConnection**ConnectionString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ConnectionString { get; set; }

        [Display(Name = "SystemReportConnection**DatabaseType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportDatabaseType DatabaseType { get; set; }

        public ICollection<SystemReport> SystemReports_SystemReportConnectionId { get; set; }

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
