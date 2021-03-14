using MES.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Data
{
    public class SystemTranslate
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Iso sign")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(5, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string LanguageIsosign { get; set; }

        [Display(Name = "Key")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Key { get; set; }

        [Display(Name = "Value")]
        public string Value { get; set; }

        [Display(Name = "Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SystemTranslateTypes.ViewsAndContents;

        [Display(Name = "Language")]
        [ForeignKey(nameof(SystemLanguage))]
        public int? LanguageId { get; set; }
        public SystemLanguage SystemLanguage { get; set; }
    }
}
