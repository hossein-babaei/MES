using MES.Application.Library.Enums;

namespace MES.Application.SearchModels.System
{
    public class SystemReportConnectionSearchModel
    {
        public string Title { get; set; }
        public string ConnectionString { get; set; }
        public SystemReportDatabaseType DatabaseType { get; set; }
    }
}
