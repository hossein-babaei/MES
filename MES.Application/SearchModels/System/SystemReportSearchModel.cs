using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models.System;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReport))]
    [SearchModelPath("/Report/SystemReport_Search", "")]
    public class SystemReportSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public SystemReportType ReportType { get; set; }
        public SystemReportDataType ReportDataType { get; set; }
        public SystemReportConnectionSearchModel SystemReportConnection { get; set; }
        public SystemReportQueryDataSearchModel SystemReportQueryData { get; set; }

        //public ICollection<SystemReportDataParameterSearchModel> SystemReportDataParameters_SystemReportId { get; set; }
    }
}
