using MES.Application.Library.Attributes;
using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/Settings/SystemLanguage_Search", "")]
    public class SystemLanguageSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string NativeName { get; set; }
        public string LanguageShortName { get; set; }
        public string RegionShortName { get; set; }
        public bool IsActive { get; set; }
        public ICollection<SystemTranslateSearchModel> SystemTranslates_LanguageId { get; set; }
        public bool IsSystemic { get; set; }
    }
}
