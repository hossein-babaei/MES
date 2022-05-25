using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemReportConnection
{
    public class SystemReportConnectionCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string ConnectionString { get; set; }
        public SystemReportDatabaseType DatabaseType { get; set; }
        public string RowId { get; set; }
    }
}
