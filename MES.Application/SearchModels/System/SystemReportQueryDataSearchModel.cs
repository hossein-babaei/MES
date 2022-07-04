using MES.Application.Library.Attributes;
using MES.Domain.Models.System;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReportQueryData))]
    [SearchModelPath("/Report/SystemReportQueryData_Search", "")]
    public class SystemReportQueryDataSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Title { get; set; }

        [LookupStatus]
        public string QueryString { get; set; }
    }
}
