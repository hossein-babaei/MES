using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemReportConnection.Custom
{
    public class EditSystemReportConnectionCustomCommand : SystemReportConnectionCommand
    {
        public EditSystemReportConnectionCustomCommand(long id, string title, string connectionString, SystemReportDatabaseType databaseType)
        {
            Id = id;
            Title = title;
            ConnectionString = connectionString;
            DatabaseType = databaseType;
        }
    }
}
