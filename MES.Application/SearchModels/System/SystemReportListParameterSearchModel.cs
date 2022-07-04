using MES.Application.Library.Attributes;
using MES.Domain.Models.System;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReportListParameter))]
    [SearchModelPath("/Report/SystemReportListParameter", "")]
    public class SystemReportListParameterSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string ListKey { get; set; }

        [LookupStatus]
        [LookupDisplayValue]
        public string ListValue { get; set; }
    }
}
