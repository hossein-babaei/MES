using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models.System;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReportParameter))]
    [SearchModelPath("/Report/SystemReportParameter_Search", "")]
    public class SystemReportParameterSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public SystemReportParameterType ParameterType { get; set; }
    }
}
