using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemReportConnectionViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemReportConnectionViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SystemReportConnectionViewModel**ConnectionString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ConnectionString { get; set; }

        [Display(Name = "SystemReportConnectionViewModel**DatabaseType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportDatabaseType DatabaseType { get; set; }
        public string RowId { get; set; }
    }
}
