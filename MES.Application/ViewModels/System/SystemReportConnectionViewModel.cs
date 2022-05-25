using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemReportConnectionViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string ConnectionString { get; set; }
        public SystemReportDatabaseType DatabaseType { get; set; }
        public string RowId { get; set; }
    }
}
