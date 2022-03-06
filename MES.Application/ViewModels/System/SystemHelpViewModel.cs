using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemHelpViewModel
    {
        public long Id { get; set; }
        public string Content { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }
        public long SystemTranslateId { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }

    public class TemplateSystemHelpVM
    {
        public long Id { get; set; }

        [Display(Name = "TemplateSystemHelpVM**Content")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Content { get; set; }

        [Display(Name = "TemplateSystemHelpVM**ValidFrom")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "TemplateSystemHelpVM**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SystemTranslateId { get; set; }

        [IgnoreProperty]
        public string UserId { get; set; }

        [StringLength(36)]
        [IgnoreProperty]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [IgnoreProperty]
        [EnumDataType(typeof(ChangeTrackerState))]
        public ChangeTrackerState RowState { get; set; } = ChangeTrackerState.None;
    }

    public class SystemHelpContentViewModel
    {
        public string Content { get; set; }
    }
}
