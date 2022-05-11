using MES.Application.ViewModels.System;
using System.Collections.Generic;
using X.PagedList;

namespace MES.Application.ViewModels.Template
{
    public class FormViewModel
    {
        public string CacheId { get; set; }
        public List<TemplateCultureModel> Cultures { get; set; }
        public SystemLanguageViewModel SystemLanguage { get; set; }
        public List<long> SystemTranslatesChangedId { get; set; }
        public List<SystemTranslateViewModel> SystemTranslateList { get; set; }
        public IPagedList<SystemTranslateViewModel> SystemTranslates { get; set; }
    }
}
