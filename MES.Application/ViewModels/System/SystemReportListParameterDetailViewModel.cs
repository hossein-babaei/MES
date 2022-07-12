using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemReportListParameterDetailViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemReportListParameterDetailViewModel**ListKey")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListKey { get; set; }

        [Display(Name = "SystemReportListParameterDetailViewModel**ListValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListValue { get; set; }

        public long ReportListParameterId { get; set; }

        public string RowId { get; set; }
    }
}
