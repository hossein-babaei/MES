using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [RelatedModel(nameof(SystemTranslate))]
    [SearchModelPath("/Settings/SystemTranslate_Search", "/Search/SystemTranslateAutoComplete")]
    public class SystemTranslateSearchModel
    {
        public long Id { get; set; }

        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Key { get; set; }

        [LookupStatus]
        [LookupDisplayValue]
        public string Value { get; set; }

        [EnumDataType(typeof(SystemTranslateTypes))]
        public SystemTranslateTypes Type { get; set; }

        [EnumDataType(typeof(SystemTranslateSystemTypes))]
        public SystemTranslateSystemTypes? SystemType { get; set; }

        public DateTime CreateDateTime { get; set; } = DateTime.Now;
        public DateTime LastModifiedDateTime { get; set; } = DateTime.Now;

        public SystemLanguageSearchModel SystemLanguage { get; set; }

        public ICollection<SystemHelpSearchModel> SystemHelps_SystemTranslateId { get; set; }
    }

    [RelatedModel(nameof(SystemTranslate))]
    [SearchModelPath("/Settings/MassTranslation_Search", "")]
    public class MassTranslationSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
