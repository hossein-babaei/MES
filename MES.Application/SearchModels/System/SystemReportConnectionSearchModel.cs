using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models.System;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemReportConnection))]
    [SearchModelPath("/Report/SystemReportConnection_Search", "")]
    public class SystemReportConnectionSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Title { get; set; }

        [LookupStatus]
        public string ConnectionString { get; set; }
        public SystemReportDatabaseType DatabaseType { get; set; }
    }
}
