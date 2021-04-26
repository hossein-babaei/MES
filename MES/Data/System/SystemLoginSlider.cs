using MES.Data.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Data
{
    [Index(nameof(RowId))]
    public class SystemLoginSlider
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "LoginSlider**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "LoginSlider**Description")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Description { get; set; }

        [Display(Name = "LoginSlider**Url")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Url { get; set; } = "#";

        [StringLength(50)]
        [Display(Name = "LoginSlider**Image")]
        public string Image { get; set; }

        [Display(Name = "LoginSlider**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; } = 1;

        [Display(Name = "LoginSlider**Language")]
        [ForeignKey(nameof(SystemLanguage))]
        public long LanguageId { get; set; }
        public SystemLanguage SystemLanguage { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
