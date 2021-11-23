using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemTranslateViewModel
    {
        public long Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public SystemTranslateTypes Type { get; set; }
        public SystemTranslateSystemTypes? SystemType { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;
        public long LanguageId { get; set; }
        public string RowId { get; set; }
    }

    public class ClientSideTranslatesVM
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string LanguageName { get; set; }
    }

    public class TemplateSystemTranslateVM
    {
        public long Id { get; set; }
        public string Key { get; set; }

        [Display(Name = "TemplateSystemTranslateVM**Value")]
        public string Value { get; set; }

        [Display(Name = "TemplateSystemTranslateVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemTranslateTypes))]
        public SystemTranslateTypes Type { get; set; } = SystemTranslateTypes.ViewsAndContents;

        [Display(Name = "TemplateSystemTranslateVM**Language")]
        public long? LanguageId { get; set; }

        [IgnoreProperty]
        public string RowId { get; set; }

        [IgnoreProperty]
        public string RegionShortName { get; set; }

        [IgnoreProperty]
        public string LanguageName { get; set; }

        [IgnoreProperty]
        [EnumDataType(typeof(ChangeTrackerState))]
        public ChangeTrackerState RowState { get; set; } = ChangeTrackerState.None;
    }
}
