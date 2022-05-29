using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;

namespace MES.Application.SearchModels.System
{
    [SearchModelPath("/Report/SystemReportConnection_Search", "")]
    public class SystemReportConnectionSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public string ConnectionString { get; set; }
        public SystemReportDatabaseType DatabaseType { get; set; }
    }
}
