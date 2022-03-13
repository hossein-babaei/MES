using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemLanguageViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemLanguageViewModel**IsoSign")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(5, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemLanguageViewModel**LanguageName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemLanguageViewModel**NativeName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NativeName { get; set; }

        [Display(Name = "SystemLanguageViewModel**LanguageShort Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(2, ErrorMessage = "{0} can be up to {1} characters long.")]
        public string LanguageShortName { get; set; }

        [Display(Name = "SystemLanguageViewModel**RegionShortName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(2, ErrorMessage = "{0} can be up to {1} characters long.")]
        public string RegionShortName { get; set; }

        [Display(Name = "SystemLanguageViewModel**IsActive?")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; }
        public bool IsSystemic { get; set; }
        public string RowId { get; set; }
    }

    public class ChangeLanguageDropDownViewModel
    {
        public string Name { get; set; }
        public string NativeName { get; set; }
        public string RegionShortName { get; set; }
    }
}
