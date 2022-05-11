using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.Template
{
    public class TemplateSystemTranslateSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Key { get; set; }
        public string Value { get; set; }
        [EnumDataType(typeof(SystemTranslateTypes))]
        public SystemTranslateTypes Type { get; set; } = SystemTranslateTypes.ViewsAndContents;
        public string RegionShortName { get; set; }
        public string LanguageName { get; set; }
        public long? LanguageId { get; set; }
        [EnumDataType(typeof(ChangeTrackerState))]
        public ChangeTrackerState RowState { get; set; } = ChangeTrackerState.None;
    }
}
