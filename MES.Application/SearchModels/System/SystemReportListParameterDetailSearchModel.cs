using MES.Application.Library.Attributes;
using MES.Domain.Models.System;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReportListParameterDetail))]
    [SearchModelPath("/Report/SystemReportListParameterDetail_Search", "")]
    public class SystemReportListParameterDetailSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string ListKey { get; set; }

        [LookupStatus]
        [LookupDisplayValue]
        public string ListValue { get; set; }

        public SystemReportListParameterSearchModel SystemReportListParameter { get; set; }
    }
}
