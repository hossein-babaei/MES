using MES.Application.Library.Attributes;
using MES.Domain.Models.System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReportListParameter))]
    [SearchModelPath("/Report/SystemReportListParameter_Search", "")]
    public class SystemReportListParameterSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public ICollection<SystemReportListParameterDetailSearchModel> SystemReportListParameterDetails { get; set; }
    }
}
