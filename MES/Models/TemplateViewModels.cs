using Helpers;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Domain.Models;
using System;
using System.Collections.Generic;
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
        public SystemLanguageViewModel SystemLanguage { get; set; }
        public List<TemplateSystemTranslateVM> SystemTranslateList { get; set; }
        public IPagedList<TemplateSystemTranslateVM> SystemTranslates { get; set; }
        public List<TemplateSystemHelpVM> SystemHelpList { get; set; }
        public IPagedList<TemplateSystemHelpVM> SystemHelps { get; set; }
    }
}
