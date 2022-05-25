using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportConnection
{
    public class EditSystemReportConnectionCommand : SystemReportConnectionCommand
    {
        public EditSystemReportConnectionCommand()
        {

        }

        public EditSystemReportConnectionCommand(long id, string title, string connectionString, SystemReportDatabaseType databaseType)
        {
            Id = id;
            Title = title;
            ConnectionString = connectionString;
            DatabaseType = databaseType;
        }
    }
}
