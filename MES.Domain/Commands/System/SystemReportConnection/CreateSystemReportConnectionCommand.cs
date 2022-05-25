using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportConnection
{
    public class CreateSystemReportConnectionCommand : SystemReportConnectionCommand
    {
        public CreateSystemReportConnectionCommand()
        {

        }

        public CreateSystemReportConnectionCommand(string title, string connectionString, SystemReportDatabaseType databaseType)
        {
            Title = title;
            ConnectionString = connectionString;
            DatabaseType = databaseType;
        }
    }
}
