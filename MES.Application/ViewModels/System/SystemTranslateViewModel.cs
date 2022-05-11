using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemTranslateViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemTranslateViewModel**Key")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Key { get; set; }

        [Display(Name = "SystemTranslateViewModel**Value")]
        public string Value { get; set; }

        [Display(Name = "SystemTranslateViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SystemTranslateTypes))]
        public SystemTranslateTypes Type { get; set; } = SystemTranslateTypes.ViewsAndContents;

        [EnumDataType(typeof(SystemTranslateSystemTypes))]
        [IgnoreProperty]
        public SystemTranslateSystemTypes? SystemType { get; set; }

        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;

        [Display(Name = "SystemTranslateViewModel**Language")]
        public long? LanguageId { get; set; }
        public string RowId { get; set; }
    }

    public class SystemTranslateManagementViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**Key")]
        public string Key { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**Value")]
        public string Value { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**Type")]
        public SystemTranslateTypes Type { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**LanguageName")]
        public string LanguageName { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**RegionShortName")]
        public string RegionShortName { get; set; }
        public string RowId { get; set; }
    }

    public class MassTranslationViewModel
    {
        [Display(Name = "SystemTranslateManagementViewModel**Key")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Key { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**Value")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Value { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**LanguageName")]
        public string LanguageName { get; set; }

        [Display(Name = "SystemTranslateManagementViewModel**RegionShortName")]
        public string RegionShortName { get; set; }

        [Required(ErrorMessage = "Filling {0} is required.")]
        public string RowId { get; set; }
    }

    public class GroupTranslateViewModel
    {
        public long Id { get; set; }
        public string Key { get; set; }
        public string Model { get; set; }
        public string Value { get; set; }
        public string Language { get; set; }
    }

    public class ClientSideTranslatesVM
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string LanguageName { get; set; }
    }

    public class TemplateSystemTranslateViewModel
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
