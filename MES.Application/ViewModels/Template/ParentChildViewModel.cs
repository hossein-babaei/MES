using MES.Application.ViewModels.System;
using System.Collections.Generic;
using X.PagedList;

namespace MES.Application.ViewModels.Template
{
    public class ParentChildViewModel
    {
        public string CacheId { get; set; }
        public List<TemplateCultureModel> Cultures { get; set; }
        public SystemLanguageViewModel SystemLanguage { get; set; }
        public List<TemplateSystemTranslateViewModel> SystemTranslateList { get; set; }
        public IPagedList<TemplateSystemTranslateViewModel> SystemTranslates { get; set; }
        public List<TemplateSystemHelpVM> SystemHelpList { get; set; }
        public IPagedList<TemplateSystemHelpVM> SystemHelps { get; set; }
    }
}
