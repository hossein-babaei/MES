using MES.Application.Library.Attributes;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    [SearchModelPath("/Settings/SystemModel_Search", "")]
    public class SystemModelViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemModelViewModel**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemModelViewModel**Path")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Path { get; set; }

        [Display(Name = "SystemModelViewModel**Namespace")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Namespace { get; set; }
        public bool IsSystemic { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RowId { get; set; }
    }
}
