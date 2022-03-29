using MES.Application.Library.Attributes;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/Settings/SystemHelp_Search", "")]
    public class SystemHelpSearchModel
    {
        public long Id { get; set; }
        public string TranslateKey { get; set; }
        public string RegionShortName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string AdminName { get; set; }
        public long SystemTranslateId { get; set; }
    }
}
