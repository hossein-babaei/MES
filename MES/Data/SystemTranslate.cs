using MES.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Data
{
    public class SystemTranslate
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemTranslate**Key")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Key { get; set; }

        [Display(Name = "SystemTranslate**Value")]
        public string Value { get; set; }

        [Display(Name = "SystemTranslate**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SystemTranslateTypes.ViewsAndContents;

        public byte? SystemType { get; set; }

        [Display(Name = "SystemTranslate**Language")]
        [ForeignKey(nameof(SystemLanguage))]
        public long? LanguageId { get; set; }
        public SystemLanguage SystemLanguage { get; set; }

        public ICollection<SystemHelp> SystemHelps { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
