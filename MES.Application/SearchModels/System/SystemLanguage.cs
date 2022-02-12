using MES.Application.SearchModels.System;
using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class SystemLanguageSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string NativeName { get; set; }
        public string LanguageShortName { get; set; }
        public string RegionShortName { get; set; }
        public bool IsActive { get; set; }
        public ICollection<SystemLoginSliderSearchModel> SystemLoginSlider_LanguageId { get; set; }
        public ICollection<SystemTranslateSearchModel> SystemTranslates_LanguageId { get; set; }
        public ICollection<SystemCompanySearchModel> SystemCompany_LanguageId { get; set; }
        public bool IsSystemic { get; set; } = false;
    }
}
