using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemReportListParameterViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemReportListParameterViewModel**ListKey")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListKey { get; set; }

        [Display(Name = "SystemReportListParameterViewModel**ListValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string ListValue { get; set; }

        public string RowId { get; set; }
    }
}
