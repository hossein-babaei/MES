using Helpers;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using X.PagedList;

namespace MES.Mvc.Models
{
    public class FormViewModel
    {
        public string CacheId { get; set; }
        public List<CultureModel> Cultures { get; set; }
        public SystemLanguage SystemLanguage { get; set; }
        public List<long> SystemTranslatesChangedId { get; set; }
        public List<SystemTranslate> SystemTranslateList { get; set; }
        public IPagedList<SystemTranslate> SystemTranslates { get; set; }
    }

    public class ParentChildViewModel
    {
        public string CacheId { get; set; }
        public List<CultureModel> Cultures { get; set; }
        public SystemLanguage SystemLanguage { get; set; }
        public List<TemplateSystemTranslateVM> SystemTranslateList { get; set; }
        public IPagedList<TemplateSystemTranslateVM> SystemTranslates { get; set; }
        public List<TemplateSystemHelpVM> SystemHelpList { get; set; }
        public IPagedList<TemplateSystemHelpVM> SystemHelps { get; set; }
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
}
