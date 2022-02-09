using MES.Application.Library.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemCompany
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemCompany**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Name { get; set; }

        [Display(Name = "SystemCompany**Language")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [ForeignKey(nameof(SystemLanguage))]
        public long LanguageId { get; set; }
        public SystemLanguage SystemLanguage { get; set; }

        public ICollection<SystemCompanyMailSetting> SystemCompanyMailSetting_SystemCompanyId { get; set; }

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
