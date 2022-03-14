using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemModelPropertyViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemModelPropertyViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Type { get; set; }

        [Display(Name = "SystemModelPropertyViewModel**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemModelPropertyViewModel**RelationType")]
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;

        [Required]
        public long SystemModelId { get; set; }
        public bool SearchVisibility { get; set; } = false;
        public string SearchQuery { get; set; }
        public string RowId { get; set; }
    }
}
