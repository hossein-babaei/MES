using MES.Application.Library.Attributes;
using MES.Application.SearchModels.System;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemLanguage
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemLanguage**IsoSign")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(5, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemLanguage**LanguageName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemLanguage**NativeName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NativeName { get; set; }

        [Display(Name = "SystemLanguage**LanguageShort Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(2, ErrorMessage = "{0} can be up to {1} characters long.")]
        public string LanguageShortName { get; set; }

        [Display(Name = "SystemLanguage**RegionShortName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(2, ErrorMessage = "{0} can be up to {1} characters long.")]
        public string RegionShortName { get; set; }

        [Display(Name = "SystemLanguage**IsActive?")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; }

        [JsonIgnore]
        public ICollection<SystemLoginSlider> SystemLoginSlider_LanguageId { get; set; }
        [JsonIgnore]
        public ICollection<SystemTranslate> SystemTranslates_LanguageId { get; set; }

        public ICollection<SystemCompany> SystemCompany_LanguageId { get; set; }

        public bool IsSystemic { get; set; } = false;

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
