using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportConnection.Custom
{
    public class CreateSystemReportConnectionCustomCommand : SystemReportConnectionCommand
    {
        public CreateSystemReportConnectionCustomCommand(string title, string connectionString, SystemReportDatabaseType databaseType)
        {
            Title = title;
            ConnectionString = connectionString;
            DatabaseType = databaseType;
        }
    }
}
