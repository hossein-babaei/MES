using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Data.System
{
    [Index(nameof(RowId))]
    public class SystemLanguage
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemLanguage**Iso Sign")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(5, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemLanguage**Language Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemLanguage**Native Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string NativeName { get; set; }

        [Display(Name = "SystemLanguage**Language Short Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(2, ErrorMessage = "{0} can be up to {1} characters long.")]
        public string LanguageShortName { get; set; }

        [Display(Name = "SystemLanguage**Region Short Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(2, ErrorMessage = "{0} can be up to {1} characters long.")]
        public string RegionShortName { get; set; }

        [Display(Name = "SystemLanguage**Is Active?")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; }

        public ICollection<SystemTranslate> SystemTranslates { get; set; }

        public bool IsSystemic { get; set; } = false;

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
