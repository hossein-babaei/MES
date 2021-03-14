using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Data
{
    public class SystemLanguage
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Iso sign")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(5, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string LanguageIsosign { get; set; }

        [Display(Name = "Is active?")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; }

        public ICollection<SystemTranslate> SystemTranslates { get; set; }
    }
}
